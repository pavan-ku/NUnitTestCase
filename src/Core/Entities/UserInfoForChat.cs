using System.Diagnostics.CodeAnalysis;

namespace Naava.Core.Entities
{
    public class UserInfoForChat : EntityBase, IEqualityComparer<UserInfoForChat>
    {
        public Guid UserId { get; set; }
        public string FirstName { get; set; }
        public string MiddleName { get; set; }
        public string LastName { get; set; }


        public bool Equals(UserInfoForChat? masterUser, UserInfoForChat? secondUser)
        {
            return secondUser.FirstName == masterUser.FirstName
            && secondUser.MiddleName == masterUser.MiddleName
            && secondUser.LastName == masterUser.LastName;

            //PropertyInfo[] pInfo = masterUser.GetType().GetProperties();
            //foreach (PropertyInfo pi in pInfo)
            //{
            //    pi.GetValue(masterUser).Equals(pi.GetValue(secondUser));
            //}
        }

        public int GetHashCode([DisallowNull] UserInfoForChat obj)
        {
            throw new NotImplementedException();
        }
    }
}
