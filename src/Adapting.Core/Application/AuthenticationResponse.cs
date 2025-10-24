namespace Adapting.Network.Providers
{
    using Core.Membership;

    public class AuthenticationResponse
    {
        public AuthenticationResponse()
        {
            this.IsValid = false;
            this.Message = string.Empty;
            this.ErrorCode = AuthErrorCode.Other;
        }

        public enum AuthErrorCode
        {
            ContactAdmin = -9,
            UserLocked = -8,
            EmptyPassword = -7,
            Other = -6,
            HasNotSiteViewPermission = -5,
            UserOrPasswordInvalid = -4,
            UserNotFound = -3,
            UserExpired = -2,
            UserDisabled = -1,
            Ok = 0
        }

        public User User { get; set; }
        public bool IsValid { get; set; }
        public string Message { get; set; }
        public AuthErrorCode ErrorCode { get; set; }
        public string ClientIP { get; set; }
    }
}
