using AgileSouthwestCMSAPI.Application.DTOs.Auth;
using AgileSouthwestCMSAPI.Application.DTOs.Cognito;
using AgileSouthwestCMSAPI.Application.Exceptions;
using AgileSouthwestCMSAPI.Infrastructure.Configuration;
using Amazon.CognitoIdentityProvider;
using Amazon.CognitoIdentityProvider.Model;
using Microsoft.Extensions.Options;

namespace AgileSouthwestCMSAPI.Application.Services;

public interface ICognitoService
{
    Task<CognitoSignupResult> SignUpAsync(string email, string password);
    Task<TokenResult> AuthenticateAsync(string email, string password);
    Task ConfirmSignUpAsync(string email, string confirmationCode);
    Task ResendConfirmationCodeAsync(string email);

    Task<TokenResult> RefreshAsync(string email);

    public Task<GetCognitoUserResult> GetUserAsync(string token);
    Task DeleteUserAsync(string sub);
    Task AdminAddUserToGroupAsync(string email, CognitoGroups group);
}

public class CognitoService(
    IAmazonCognitoIdentityProvider provider,
    IOptions<CognitoSettings> settingsOptions
) : ICognitoService
{
    private readonly CognitoSettings _settings = settingsOptions.Value;

    public async Task<CognitoSignupResult> SignUpAsync(string email, string password)
    {
        try
        {
            var request = new SignUpRequest
            {
                ClientId = _settings.ClientId,
                Username = email,
                Password = password,
                UserAttributes =
                [
                    new AttributeType { Name = "email", Value = email },
                ]
            };

            var response = await provider.SignUpAsync(request);

            return new CognitoSignupResult
            {
                CognitoSub = response.UserSub,
                UserConfirmed = response.UserConfirmed ?? false
            };
        }
        catch (UsernameExistsException)
        {
            throw new CognitoValidationException("User already exists.");
        }
        catch (InvalidPasswordException ex)
        {
            throw new CognitoValidationException(ex.Message);
        }
        catch (InvalidParameterException ex)
        {
            throw new CognitoValidationException(ex.Message);
        }
    }

    public async Task<TokenResult> AuthenticateAsync(string email, string password)
    {
        try
        {
            var request = new InitiateAuthRequest
            {
                ClientId = _settings.ClientId,
                AuthFlow = AuthFlowType.USER_PASSWORD_AUTH,
                AuthParameters = new Dictionary<string, string>
                {
                    ["USERNAME"] = email,
                    ["PASSWORD"] = password,
                }
            };

            var response = await provider.InitiateAuthAsync(request);

            var auth = response.AuthenticationResult;
            if (auth == null)
                throw new CognitoValidationException("Authentication failed: no tokens returned.");

            return new TokenResult
            {
                AccessToken = auth.AccessToken ?? string.Empty,
                IdToken = auth.IdToken ?? string.Empty,
                RefreshToken = auth.RefreshToken ?? string.Empty
            };
        }
        catch (NotAuthorizedException)
        {
            throw new CognitoValidationException("Invalid email or password.");
        }
        catch (UserNotConfirmedException)
        {
            throw new UserNotConfirmedAuthException("Please confirm your email before logging in.");
        }
        catch (UserNotFoundException)
        {
            throw new CognitoValidationException("User not found.");
        }
        catch (PasswordResetRequiredException)
        {
            throw new CognitoValidationException("Password reset is required.");
        }
        catch (InvalidParameterException ex)
        {
            throw new CognitoValidationException(ex.Message);
        }
        catch (InvalidLambdaResponseException ex)
        {
            throw new CognitoValidationException(ex.Message);
        }
        catch (TooManyRequestsException)
        {
            throw new CognitoValidationException("Too many requests. Please try again later.");
        }
    }

    public async Task ConfirmSignUpAsync(string email, string confirmationCode)
    {
        try
        {
            var request = new ConfirmSignUpRequest
            {
                ClientId = _settings.ClientId,
                Username = email,
                ConfirmationCode = confirmationCode,
            };

            await provider.ConfirmSignUpAsync(request);
        }
        catch (CodeMismatchException)
        {
            throw new CognitoValidationException("Invalid confirmation code.");
        }
        catch (ExpiredCodeException)
        {
            throw new CognitoValidationException("Confirmation code expired.");
        }
        catch (UserNotFoundException)
        {
            throw new CognitoValidationException("User not found.");
        }
        catch (NotAuthorizedException)
        {
            throw new CognitoValidationException("User is already confirmed.");
        }
        catch (InvalidParameterException ex)
        {
            throw new CognitoValidationException(ex.Message);
        }
    }

    public async Task ResendConfirmationCodeAsync(string email)
    {
        try
        {
            var request = new ResendConfirmationCodeRequest
            {
                ClientId = _settings.ClientId,
                Username = email,
            };

            await provider.ResendConfirmationCodeAsync(request);
        }
        catch (UserNotFoundException)
        {
            throw new CognitoValidationException("User not found.");
        }
        catch (InvalidParameterException ex)
        {
            throw new CognitoValidationException(ex.Message);
        }
        catch (TooManyRequestsException)
        {
            throw new CognitoValidationException("Too many requests. Please try again later.");
        }
    }

    public async Task<TokenResult> RefreshAsync(string refreshToken)
    {
        var request = new GetTokensFromRefreshTokenRequest
        {
            ClientId = _settings.ClientId,
            RefreshToken = refreshToken
        };
        try
        {
            var response = await provider.GetTokensFromRefreshTokenAsync(request);
            var result = response.AuthenticationResult;
            return new TokenResult
            {
                AccessToken = result.AccessToken,
                IdToken = result.IdToken,
                RefreshToken = result.RefreshToken
            };
        }
        catch (ForbiddenException e)
        {
            throw new CognitoValidationException("Forbidden");
        }
        catch (InternalErrorException e)
        {
            throw new CognitoValidationException("Internal error");
        }
        catch (InvalidLambdaResponseException)
        {
            throw new CognitoValidationException("Invalid lambda response");
        }
        catch (InvalidParameterException)
        {
            throw new CognitoValidationException("Invalid parameter");
        }
        catch (NotAuthorizedException)
        {
            throw new CognitoValidationException("Not authorized");
        }
        catch (RefreshTokenReuseException)
        {
            throw new CognitoValidationException("Refresh can't be reused");
        }
        catch (ResourceNotFoundException)
        {
            throw new CognitoValidationException("Resource not found");
        }
        catch (TooManyRequestsException)
        {
            throw new CognitoValidationException("Too many requests");
        }
        catch (UnexpectedLambdaException)
        {
            throw new CognitoValidationException("Unexpected lambda");
        }
        catch (UserLambdaValidationException)
        {
            throw new CognitoValidationException("Couldn't validate lambda");
        }
        catch (UserNotFoundException)
        {
            throw new CognitoValidationException("User not found");
        }
    }

    public async Task<GetCognitoUserResult> GetUserAsync(string token)
    {
        var request = new GetUserRequest { AccessToken = token };
        var result = await provider.GetUserAsync(request);
        return new GetCognitoUserResult { Email = result.Username };
    }

    public async Task DeleteUserAsync(string sub)
    {
        try
        {
            var request = new AdminDeleteUserRequest
            {
                UserPoolId = _settings.UserPoolId,
                Username = sub
            };

            await provider.AdminDeleteUserAsync(request);
        }
        catch
        {
            // We intentionally swallow errors here
            // because this is compensation logic
        }
    }

    public async Task AdminAddUserToGroupAsync(string username, CognitoGroups group)
    {
        try
        {
            var groupRequest = new AdminAddUserToGroupRequest
            {
                GroupName = group.ToString(), Username = username, UserPoolId = _settings.UserPoolId
            };
            await provider.AdminAddUserToGroupAsync(groupRequest);
        }
        catch (UserNotFoundException)
        {
            throw new CognitoValidationException("User not found.");
        }
        catch (GroupExistsException)
        {
            throw new CognitoValidationException("User already in group.");
        }
        catch (InvalidParameterException ex)
        {
            throw new CognitoValidationException(ex.Message);
        }
        catch (LimitExceededException)
        {
            throw new CognitoValidationException("Too many requests. Please try again later.");
        }
        catch (NotAuthorizedException)
        {
            throw new CognitoValidationException("User is not authorized to add user to group.");
        }
        catch (ResourceNotFoundException)
        {
            throw new CognitoValidationException("Group not found.");
        }
        catch(Exception e)
        {
            throw new CognitoValidationException("Failed to add user to group.");
        }
        
    }
}