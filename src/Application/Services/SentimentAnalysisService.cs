using AutoMapper;
using Microsoft.EntityFrameworkCore;
using Naava.Application.DTO.Auditable;
using Naava.Application.DTO.EntityResponse;
using Naava.Application.DTO.SendPostCareSurvey;
using Naava.Application.DTO.SurveyAnswer;
using Naava.Application.Helpers;
using Naava.Application.Interfaces;
using Naava.Common;
using Naava.Core.Entities;
using Naava.Core.Enums;
using Naava.Infrastructure.Repository.Interfaces;
using Naava.Infrastructure.Specifications;
using Naava.Infrastructure.Specifications.Interfaces;
using Serilog;
using System.Linq.Expressions;
using Enum = System.Enum;

namespace Naava.Application.Services
{
    public class SentimentAnalysisService : ISentimentAnalysisService
    {
        private readonly IRepositoryFactory _repositoryFactory;
        private readonly IMapper _mapper;
        private BaseSpecification<SendPostCareSurvey> specification;
        private Expression<Func<SendPostCareSurvey, bool>> expression;

        private const string AlreadyExistsStr = "SendPostCareSurvey  already exists";
        private const string DoesNotExistStr = "SendPostCareSurvey does not exist";

        private int pageSize = 30;
        private int pageNumber = 0;

        public SentimentAnalysisService(IRepositoryFactory repositoryFactory,
            IMapper mapper)
        {
            _repositoryFactory = repositoryFactory;
            _mapper = mapper;
        }


        public Task<EntityResponseModel?> UpdateAsync(IAuditableRequest model)
        {
            throw new NotImplementedException();
        }

        public Task<EntityResponseModel?> CreateAsync(IAuditableRequest model)
        {
            throw new NotImplementedException();
        }

        public async Task<EntityResponseModel?> GetAsync(FilterCondition? filterCondition = null)
        {
            SentimentAnalysisResponse sentimentAnalysisResponses = new();
            List<SendPostCareSurveyResponse> surveyAnswerResponse = new();
            List<SendPostCareSurvey> answerresponse = new();
            expression = v => v.IsDeleted != true;

            var sortField = "none";
            var sortOrder = 1;
            if (filterCondition != null)
            {
                sortField = filterCondition.SortField;
                sortOrder = filterCondition.SortOrder;
                pageNumber = filterCondition.PageNumber;
                pageSize = filterCondition.PageSize;

                expression = expression.GetExpressionFromProperties(new SendPostCareSurvey(), filterCondition);
            }
            int count = await _repositoryFactory.GetRepository<SendPostCareSurvey>().CountAsync(expression);
            Log.Information("SendPostCareSurvey count {@Count}", count);

            var _pages = Math.Round(count / (double)pageSize, MidpointRounding.ToPositiveInfinity);
            if (count != 0)
            {

                answerresponse = _repositoryFactory.GetRepository<SendPostCareSurvey>().Find(GetSpecification(expression, sortField, sortOrder)).ToList();
                if (answerresponse != null)
                {
                    surveyAnswerResponse = _mapper.Map<List<SendPostCareSurvey>, List<SendPostCareSurveyResponse>>(answerresponse);

                    decimal value = (decimal)0.25;
                    var questionaree = surveyAnswerResponse.SelectMany(a => a.Questionnaire).ToList();

                    #region YesOrNoCount
                    decimal yesCount = 0;
                    decimal noCount = 0;

                    foreach (var answer in questionaree)
                    {
                        if (answer.AnswerType == Core.Enums.AnswerTypeEnum.YesOrNo)
                        {
                            var userAnswerEnum = (YesOrNo)Enum.Parse(typeof(YesOrNo), answer.UserAnswer.First().Value);
                            switch (userAnswerEnum)
                            {
                                case YesOrNo.Yes:
                                    yesCount++;
                                    break;
                                case YesOrNo.No:
                                    noCount++;
                                    break;
                                default:
                                    break;
                            }
                        }
                    }

                    decimal positiveYesorNo = 0;
                    decimal negativeYesorNo = 0;
                    if (yesCount != 0 && noCount != 0)
                    {
                        positiveYesorNo = (yesCount / noCount * value);
                        negativeYesorNo = (noCount / yesCount * value);

                    }
                    else if (yesCount == 0 && noCount != 0)
                    {
                        negativeYesorNo = value;
                    }
                    else if (yesCount != 0 && noCount == 0)
                    {
                        positiveYesorNo = value;
                    }
                    #endregion

                    #region Count ofMultipleChoice

                    decimal GoodCount = 0; decimal VeryGoodCount = 0; decimal AverageCount = 0; decimal BadCount = 0; decimal veryBadCount = 0;
                    foreach (var multiple in questionaree)
                    {
                        if (multiple.AnswerType == Core.Enums.AnswerTypeEnum.MultipleChoice)
                        {
                            var userAnswerEnum = (MultipleChoice)Enum.Parse(typeof(MultipleChoice), multiple.UserAnswer.First().Value);
                            switch (userAnswerEnum)
                            {
                                case MultipleChoice.VeryGood:
                                    VeryGoodCount++;
                                    break;
                                case MultipleChoice.Good:
                                    GoodCount++; break;
                                case MultipleChoice.Average:
                                    AverageCount++; break;
                                case MultipleChoice.Bad:
                                    BadCount++; break;
                                case MultipleChoice.veryBad:
                                    veryBadCount++; break;
                                default:
                                    break;
                            }
                        }
                        else
                        {

                        }
                    }
                    decimal positiveMultipleChoice = 0;
                    decimal negativeMultipleChoice = 0;
                    decimal denominatorMultipleChoice = VeryGoodCount + GoodCount + AverageCount + BadCount + veryBadCount;
                    if (denominatorMultipleChoice != 0)
                    {
                        positiveMultipleChoice = ((VeryGoodCount + GoodCount) / denominatorMultipleChoice * value);
                        negativeMultipleChoice = ((AverageCount + BadCount + veryBadCount) / denominatorMultipleChoice * value);
                    }
                    #endregion

                    #region Count of RateingScaleAnswers
                    decimal rateingscaleone = 0; decimal rateingscaletwo = 0;
                    decimal rateingscaletheree = 0; decimal rateingscalefour = 0;
                    decimal rateingscaleFive = 0;
                    foreach (var rateing in questionaree)
                    {
                        if (rateing.AnswerType == Core.Enums.AnswerTypeEnum.RatingScale)
                        {
                            if (Enum.TryParse(rateing.UserAnswer.First().Value, out RatingScale userAnswerEnum))
                            {
                                switch (userAnswerEnum)
                                {
                                    case RatingScale.One:
                                        rateingscaleone++; break;
                                    case RatingScale.Two:
                                        rateingscaletwo++; break;
                                    case RatingScale.Three:
                                        rateingscaletheree++; break;
                                    case RatingScale.Four:
                                        rateingscalefour++; break;
                                    case RatingScale.Five:
                                        rateingscaleFive++; break;
                                    default:
                                        break;

                                }
                            }
                            else
                            {


                            }


                        }
                    }
                    decimal positiveratescaling = 0;
                    decimal negativeratescaling = 0;
                    decimal denominatorRatingScale = rateingscaleone + rateingscaletwo + rateingscaletheree + rateingscalefour + rateingscaleFive;

                    if (denominatorRatingScale != 0)
                    {
                        positiveratescaling = ((rateingscalefour + rateingscaleFive) / denominatorRatingScale * value);
                        negativeratescaling = ((rateingscaleone + rateingscaletwo + rateingscaletheree) / denominatorRatingScale * value);
                    }

                    #endregion

                    #region Count Of StarRateingVaues
                    decimal onestar = 0; decimal twostar = 0; decimal threestar = 0; decimal fourstar = 0; decimal fivestar = 0;
                    foreach (var starRate in questionaree)
                    {
                        if (starRate.AnswerType == Core.Enums.AnswerTypeEnum.StarRating)
                        {
                            var userAnswerEnum = (StarRating)Enum.Parse(typeof(StarRating), starRate.UserAnswer.First().Value);
                            switch (userAnswerEnum)
                            {
                                case StarRating.OneStar:
                                    onestar++;
                                    break;
                                case StarRating.TwoStar:
                                    twostar++; break;
                                case StarRating.ThreeStar:
                                    threestar++; break;
                                case StarRating.FourStar:
                                    fourstar++; break;
                                case StarRating.FiveStar:
                                    fivestar++; break;
                                default:
                                    break;
                            }


                        }
                    }
                    decimal positiveStarRating = 0;
                    decimal negativeStarRating = 0;

                    decimal denominatorStarRating = onestar + twostar + threestar + fourstar + fivestar;

                    if (denominatorStarRating != 0)
                    {
                        positiveStarRating = ((fourstar + fivestar) / denominatorStarRating * value);
                        negativeStarRating = ((onestar + twostar + threestar) / denominatorStarRating * value);
                    }


                    #endregion

                    #region OverAll FeedBack
                    decimal OverAllPositiveFeedBack = ((value * positiveYesorNo) + (value * positiveMultipleChoice) + (value * positiveratescaling) + (value * positiveStarRating));


                    decimal OverallNegativeFeedBack = ((value * negativeYesorNo) + (value * negativeMultipleChoice) + (value * negativeratescaling) + (value * negativeStarRating));

                    if (OverAllPositiveFeedBack > OverallNegativeFeedBack)
                    {
                        sentimentAnalysisResponses.PositiveFeedBack = "PositiveFeedBack";

                    }
                    else
                    {
                        sentimentAnalysisResponses.NegativeFeedBack = "Negative FeedBack";


                    }

                    #endregion


                }
            }

            return new EntityResponseModel
            {
                APIResponse = APIResponseHelper.Getinstance().ConvertToAPIResponse(sentimentAnalysisResponses),
                Entity = null,
                EntityResponse = sentimentAnalysisResponses
            };
        }

        public Task<bool> DeleteAsync(int id)
        {
            throw new NotImplementedException();
        }
        #region Private Methods
        private ISpecification<SendPostCareSurvey> GetSpecification(Expression<Func<SendPostCareSurvey, bool>> expression = null, string sortField = "none", int sortOrder = -1)
        {
            specification = new BaseSpecification<SendPostCareSurvey>(expression);
            specification.IncludeExp = p => p.Include(o => o.Survey);
            if (sortField != "none" && !string.IsNullOrEmpty(sortField))
                specification.OrderByDescending = p => p.GetSortOrder(sortField, sortOrder);
            else
                specification.OrderByDescending = p => p.OrderByDescending(p => p.IsDeleted)
                                                   .ThenByDescending(p => p.CreatedDate)
                                                   .ThenByDescending(p => p.Id);
            specification.IsPagingEnabled = true;
            specification.Skip = (pageNumber) * pageSize;
            specification.Take = pageSize;

            return specification;
        }
        #endregion
    }
}
