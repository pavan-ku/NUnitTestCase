using Naava.Core.Entities.BaseEntity;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Naava.Core.Entities
{
    public class CommunicationDetail : AuditableEntity
    {

        private Phone personal1Value;
        private string personal1;

        [NotMapped]
        public Phone Personal1Value
        {
            get { return JsonSerializer.Deserialize<Phone>(personal1); }
            set
            {
                personal1Value = value;
                personal1 = JsonSerializer.Serialize(value);

            }
        }

        [JsonIgnore]
        public string Personal1
        {
            get
            {
                return personal1;
            }
            set
            {
                personal1 = value;
                personal1Value = JsonSerializer.Deserialize<Phone>(value);
            }
        }

        private Phone personal2Value;
        private string? personal2;

        [NotMapped]
        public Phone Personal2Value
        {
            get { return JsonSerializer.Deserialize<Phone>(personal2); }
            set
            {
                personal2Value = value;
                personal2 = JsonSerializer.Serialize(value);

            }
        }


        [JsonIgnore]
        public string? Personal2
        {
            get
            {
                return personal2;
            }
            set
            {
                personal2 = value;
                personal2Value = JsonSerializer.Deserialize<Phone>(value);
            }
        }
        private Phone mobileValue;
        private string? mobile;

        [NotMapped]
        public Phone MobileValue
        {
            get { return JsonSerializer.Deserialize<Phone>(mobile); }
            set
            {
                mobileValue = value;
                mobile = JsonSerializer.Serialize(value);

            }
        }


        [JsonIgnore]
        public string? Mobile
        {
            get
            {
                return mobile;
            }
            set
            {
                mobile = value;
                mobileValue = JsonSerializer.Deserialize<Phone>(value);
            }
        }

        public string Email { get; set; }
        public bool OkayToMail { get; set; }

        public string PrefferedContactOption { get; set; }
        public Guid UserId { get; set; }
        public virtual User? User { get; set; }


    }
    public record Phone
    {
        public string PhoneNumber { get; set; }
        public bool OkayToCall { get; set; }
        public bool? OkayToSMS { get; set; }

    }





}
