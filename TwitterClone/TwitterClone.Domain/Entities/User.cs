using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TwitterClone.Domain.Entities
{
    public class User:BaseEnitiies, IFollowable, INotifiable
    {
        public User() : base(Guid.NewGuid())
        {

        }

        private string _firstName;
        private string _lastName;
        private string _email;
        private string? _phoneNumber;

        private string _passwordHash;


        public List<UserRole> UserRoles { get; set; } = new List<UserRole>();


        public string FirstName
        {
            get { return _firstName; }
            set { _firstName = value; }
        }

        public string LastName
        {
            get { return _lastName; }
            set { _lastName = value; }
        }

        public string Email
        {
            get { return _email; }
            set { _email = value; }
        }


        public string? UserName { get; set; }
        public string? Bio { get; set; }
        public string? AvatarUrl { get; set; }

        public string? PhoneNumber
        {
            get { return _phoneNumber; }
            set { _phoneNumber = value; }
        }

        public string PasswordHash
        {
            get{ return _passwordHash; }
            set{ _passwordHash = value; }
        }

        private List<Guid> _followers = new List<Guid>();
        private List<Guid> _inComingNotifications = new List<Guid>();

        public override string Description()
        {
            var baseRecord = base.Description();
            return $"{baseRecord}, FirstName: {FirstName}, LastName: {LastName}, Email: {Email}";
        }

        public void Follow(Guid userId)
        {
            if (!_followers.Contains(userId))
            {
                _followers.Add(userId);
            }
        }

        public void UnFollow(Guid userId)
        {
            if (_followers.Contains(userId))
            {
                _followers.Remove(userId);
            }
        }

        public void AddNotification(Guid notificationId)
        {
            if (!_inComingNotifications.Contains(notificationId))
            {
                _inComingNotifications.Add(notificationId);
            }
        }


    }
}
