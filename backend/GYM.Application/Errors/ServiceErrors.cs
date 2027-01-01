using GYM.Application.Helpers;
using GYM.Domain.Shared;

namespace GYM.Application.Errors;

public static class ServiceErrors
{
    public static class Common
    {
        public static readonly Error Unexpected = new(
            "Common.Unexpected",
            "An unexpected error occurred.");

        public static readonly Error NotFound = new(
            "Common.NotFound",
            "The requested resource was not found.");
    }

    public static class Trainer
    {
        public static readonly Error NotFound = new(
            "Trainer.NotFound",
            "The trainer was not found.");

        public static class Person
        {
            public static readonly Error AlreadyAssociatedWithTrainer = new(
                "Trainer.Person.AlreadyAssociatedWithTrainer",
                "The person is already associated with a trainer.");
        }
    }

    public static class Member
    {
        public static readonly Error NotFound = new(
            "Member.NotFound",
            "The member was not found.");

        public static class Person
        {
            public static readonly Error AlreadyAssociatedWithMember = new(
                "Member.Person.AlreadyAssociatedWithMember",
                "The person is already associated with a member.");
        }

        public static class Trainer
        {
            public static readonly Error AlreadyAssociatedWithMember = new(
                "Member.Trainer.AlreadyAssociatedWithMember",
                "The trainer is already associated with a member.");
        }
    }

    public static class MembershipPlan
    {
        public static class Name
        {
            public static readonly Error AlreadyExists = new(
                "MembershipPlan.Name.AlreadyExists",
                "Membership plan name already exists.");
        }
    }

    public static class Subscription
    {
        public static class Member
        {
            public static readonly Error OverlappingActiveSubscription = new(
                "Subscription.Member.OverlappingActiveSubscription",
                "The member already has an overlapping active subscription.");
        }

        public static class MembershipPlan
        {
            public static readonly Error GymMismatch = new(
                "Subscription.MembershipPlan.GymMismatch",
                "The membership plan does not belong to the same gym as the member.");
        }
    }

    public static class Exercise
    {
        public static class Name
        {
            public static readonly Error AlreadyExists = new(
                "Exercise.Name.AlreadyExists",
                "Exercise name already exists.");
        }
    }

    public static class Attendance
    {
        public static class Member
        {
            public static readonly Error NoActiveSubscription = new(
                "Attendance.Member.NoActiveSubscription",
                "The member must have an active subscription to check in.");

            public static readonly Error OpenAttendanceAlreadyExists = new(
                "Attendance.Member.OpenAttendanceAlreadyExists",
                "The member already has an open attendance record.");
        }
    }

    public static class User
    {
        public static class Person
        {
            public static readonly Error AlreadyAssociatedWithUser = new(
                "User.Person.AlreadyAssociatedWithUser",
                "The person is already associated with a user.");
        }

        public static class Username
        {
            public static readonly Error AlreadyExists = new(
                "User.Username.AlreadyExists",
                "Username already exists.");
        }
    }

    public static class WorkoutPlanExercise
    {
        public static readonly Error AlreadyExists = new(
            "WorkoutPlanExercise.AlreadyExists",
            "This exercise is already added to the workout plan.");

        public static readonly Error ExerciseNotInWorkoutPlanGym = new(
            "WorkoutPlanExercise.ExerciseNotInWorkoutPlanGym",
            "The exercise is not from the same gym as the workout plan.");

        public static readonly Error ExerciseNotFound = new(
            "WorkoutPlanExercise.ExerciseNotFound",
            "The exercise was not found.");

        public static readonly Error WorkoutPlanNotFound = new(
            "WorkoutPlanExercise.WorkoutPlanNotFound",
            "The workout plan was not found.");
    }

    public static class RefreshToken
    {
        public static readonly Error Duplicate = new(
            "RefreshToken.Duplicate",
            "A refresh token with the same value already exists.");
    }

    public static class AuthService
    {
        public static readonly Error InvalidCredentials = new(
            "AuthService.InvalidCredentials",
            "Invalid credentials.");

        public static readonly Error UserNotActive = new(
            "AuthService.UserNotActive",
            "This user account has been deactivated.");

        public static readonly Error InvalidRefreshToken = new(
            "AuthService.InvalidRefreshToken",
            "The provided refresh token is invalid.");

        public static readonly Error UserNotFound = new(
            "AuthService.UserNotFound",
            "The user was not found.");

        public static readonly Error ConcurrencyConflict = new(
            "AuthService.ConcurrencyConflict",
            "A concurrency conflict occurred while saving the refresh token.");

        public static readonly Error EmailAlreadyExists = new(
            "AuthService.EmailAlreadyExists",
            "The email address is already in use.");

        public static readonly Error UsernameAlreadyExists = new(
            "AuthService.UsernameAlreadyExists",
            "The username is already in use.");

        public static readonly Error EmailNotVerified = new(
            "AuthService.EmailNotVerified",
            "Verify your email address before signing in.");

        public static readonly Error TermsNotAccepted = new(
            "AuthService.TermsNotAccepted",
            "You must accept the Terms & Conditions.");
    }

    public static class EmailVerification
    {
        public static readonly Error InvalidOrExpired = new(
            "EmailVerification.InvalidOrExpired",
            "The verification link is invalid or has expired. Request a new link and try again.");
    }

    public static class GoogleAuth
    {
        public static readonly Error NotConfigured = new(
            "GoogleAuth.NotConfigured",
            "Google sign-in is not configured on the server.");

        public static readonly Error InvalidCode = new(
            "GoogleAuth.InvalidCode",
            "Google sign-in could not be verified. Please try again.");

        public static readonly Error EmailNotVerified = new(
            "GoogleAuth.EmailNotVerified",
            "Your Google account email address must be verified before signing in.");

        public static readonly Error ProviderUnavailable = new(
            "GoogleAuth.ProviderUnavailable",
            "Unable to reach Google sign-in right now. Please try again.");
    }

    public static class PasswordReset
    {
        public static readonly Error InvalidOrExpired = new(
            "PasswordReset.InvalidOrExpired",
            "The password reset link is invalid or has expired. Request a new link and try again.");

        public static readonly Error ResendTooSoon = new(
            "PasswordReset.ResendTooSoon",
            "Please wait before requesting another password reset link.");

        public static readonly Error ResendLimitExceeded = new(
            "PasswordReset.ResendLimitExceeded",
            "Too many password reset requests. Please try again later.");
    }

    public static class WorkoutPlan
    {
        public static readonly Error MemberGymMismatch = new(
            "WorkoutPlan.MemberGymMismatch",
            "The member is not from the same gym as the workout plan.");

        public static readonly Error TrainerGymMismatch = new(
            "WorkoutPlan.TrainerGymMismatch",
            "The trainer is not from the same gym as the workout plan.");
    }

    public static class Gym
    {
        public static readonly Error NotFound = new(
            "Gym.NotFound",
            "The gym was not found.");
    }

    public static class Password
    {
        public static readonly Error Required = new(
            "Password.Required",
            "Password is required.");

        public static readonly Error TooShort = new(
            "Password.TooShort",
            $"Password must be at least {PasswordHelper.MinimumLength} characters long.");

        public static readonly Error TooLong = new(
            "Password.TooLong",
            $"Password cannot exceed {PasswordHelper.MaximumLength} characters.");
    }
}