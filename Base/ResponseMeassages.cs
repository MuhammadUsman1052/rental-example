namespace RentalSystem.Base
{
    public class ResponseMeassages
    {
        public static string Success { get; } = "Success";
        public static string Failure { get; } = "Fail";
        public static string Exception { get; } = "Exception";


        //Success Messages
        public const string CreatedSuccessfully = "record created successfully.";
        public const string UpdatedSuccessfully = "record updated successfully.";
        public const string OTPVerified = "OTP verified Successfully.";
        public const string DeletedSuccessfully = "record deleted successfully.";
        public const string RetrievedSuccessfully = "records retrieved successfully.";
        public const string OperationSuccessful = "Operation completed successfully.";
        public const string LoggedInSuccessfully = "User logged in successfully.";
        public const string RegisteredSuccessfully = "User registered successfully.";
        public const string PasswordResetSuccessfully = "Password reset successfully.";
        public const string PasswordChangedSuccessfully = "Password Changed successfully.";

        //2. Error Messages
        public const string AlreadyExists = "already exists.";
        public const string AccountVerified = "Account Verified Successfully";
        public const string AccountUnVerified = "Account UnVerified !!";
        public const string InvalidOTP = "Invalid OTP";
        public const string EmailSentSuccessfully = "Email Sent Successfully";
        public const string OTPExpired = "OTP Expired";
        public const string NotFound = "not found.";
        public const string OperationFailed = "An error occurred while processing {0}.";
        public const string InvalidInput = "Invalid input for {0}.";
        public const string UnauthorizedAccess = "You are not authorized to access {0}.";
        public const string ForbiddenAccess = "Access to {0} is forbidden.";
        public const string InvalidCredentials = "Invalid Email or password.";
        public const string InvalidEmail = "Invalid Email.";
        public const string InvalidPassword = "Invalid Password.";
        public const string DuplicateRecord = "Duplicate record found for {0}.";
        public const string RecordInUse = "{0} cannot be deleted as it is in use.";
        public const string SomethingWentWrong = "something went wrong";
        public const string RatingForOnlyCustomer = "Only Customer can give rating to Service";
        public const string ReviewForOnlyCustomer = "Only Customer can give Review to Service";
        public const string NoReview = "There is no review for this service";
        //3. Information Messages
        public const string NoRecordsFound = "No records found";
        public const string PendingApproval = "{0} is pending approval.";
        public const string PasswordResetLinkSent = "A password reset link has been sent to your email.";
        public const string TokenExpired = "The token for {0} has expired.";
        public const string SessionExpired = "Your session has expired. Please log in again.";
        public static string FormatMessage(string template, string entityName)
        {
            return string.Format(template, entityName);
        }
    }
}
