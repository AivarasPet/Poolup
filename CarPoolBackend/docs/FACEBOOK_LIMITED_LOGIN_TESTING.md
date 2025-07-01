# Facebook Authentication Testing Guide

This guide explains how to test both Facebook Limited Login and Facebook Basic Authentication implementations in the CarPool backend.

## Overview

The CarPool backend supports two Facebook authentication methods:

1. **Facebook Limited Login** - Privacy-focused authentication for iOS that returns minimal user data via OIDC JWT tokens
2. **Facebook Basic Authentication** - Standard Facebook authentication for Android/Web that uses access tokens and Graph API

### Facebook Limited Login (iOS)
- Uses OIDC JWT tokens
- Returns minimal user data (ID and name only)
- Complies with Apple's App Store requirements
- Can only be generated through native iOS apps or React Native

### Facebook Basic Authentication (Android/Web)
- Uses standard Facebook access tokens
- Fetches full user data (ID, name, email, picture) via Graph API
- Works with web browsers and Android apps
- Supports broader Facebook API access

## Prerequisites

1. **Facebook App Configuration**
   - Access to your Facebook Developer Console
   - CarPool app configured with Limited Login enabled
   - iOS Bundle ID configured

2. **Backend Setup**
   - Facebook App ID and App Secret configured in `appsettings.json`
   - Backend running locally or deployed

3. **iOS Development Environment**
   - Xcode with iOS simulator or physical device
   - Facebook iOS SDK integrated

## API Endpoints

- `POST /api/auth/login-facebook-limited` - For iOS Limited Login tokens
- `POST /api/auth/login-facebook-basic` - For Android/Web basic access tokens

Both endpoints accept the same request format:
```json
{
  "token": "your-facebook-token-here"
}
```

## Testing Methods

### Method 1: Facebook Basic Authentication (Web/Browser Testing)

The easiest way to test is using the Facebook Basic Authentication with web browser:

```javascript
// In browser console or HTML page
FB.login(function(response) {
    if (response.status === 'connected') {
        console.log('Access Token:', response.authResponse.accessToken);
        
        // Test backend API
        fetch('http://localhost:5000/api/auth/login-facebook-basic', {
            method: 'POST',
            headers: {
                'Content-Type': 'application/json',
            },
            body: JSON.stringify({ 
                token: response.authResponse.accessToken 
            })
        })
        .then(response => response.json())
        .then(data => console.log('Backend Response:', data));
    }
}, {scope: 'email'});
```

### Method 2: iOS Native App (Limited Login)

For production testing, implement Limited Login in your iOS app:

```swift
import FacebookLogin

class LoginViewController: UIViewController {
    
    @IBAction func loginWithFacebook(_ sender: UIButton) {
        let loginManager = LoginManager()
        
        loginManager.logIn(permissions: [], from: self) { result, error in
            if let error = error {
                print("Login error: \(error.localizedDescription)")
                return
            }
            
            guard case .success(_, _, let token) = result else {
                print("Login cancelled or failed")
                return
            }
            
            print("Limited Login Token: \(token.tokenString)")
            
            // Test backend API
            self.testBackendAPI(token: token.tokenString)
        }
    }
    
    private func testBackendAPI(token: String) {
        let url = URL(string: "http://localhost:5000/api/auth/login-facebook-limited")!
        var request = URLRequest(url: url)
        request.httpMethod = "POST"
        request.setValue("application/json", forHTTPHeaderField: "Content-Type")
        
        let payload = ["token": token]
        request.httpBody = try? JSONSerialization.data(withJSONObject: payload)
        
        URLSession.shared.dataTask(with: request) { data, response, error in
            if let error = error {
                print("API Error: \(error.localizedDescription)")
                return
            }
            
            if let data = data {
                print("API Response: \(String(data: data, encoding: .utf8) ?? "Invalid response")")
            }
        }.resume()
    }
}
```

### Method 2: React Native

For React Native applications:

```javascript
import { LoginManager, AuthenticationToken } from 'react-native-fbsdk-next';

const loginWithFacebook = async () => {
  try {
    const result = await LoginManager.logInWithPermissions([]);
    
    if (result.isCancelled) {
      console.log('Login cancelled');
      return;
    }
    
    // Get the authentication token (Limited Login)
    const authToken = await AuthenticationToken.getAuthenticationTokenIOS();
    
    if (authToken) {
      console.log('Limited Login Token:', authToken.authenticationToken);
      
      // Send to backend
      const response = await fetch('http://localhost:5000/api/auth/login-facebook-limited', {
        method: 'POST',
        headers: {
          'Content-Type': 'application/json',
        },
        body: JSON.stringify({ token: authToken.authenticationToken })
      });
      
      const data = await response.json();
      console.log('Backend Response:', data);
    }
  } catch (error) {
    console.error('Login error:', error);
  }
};
```

### Method 3: Backend Testing with Mock Token

For backend-only testing, you can create a mock JWT token or use integration tests:

```bash
# Test Limited Login endpoint (will fail as expected with mock token)
curl -X POST http://localhost:5000/api/auth/login-facebook-limited \
  -H "Content-Type: application/json" \
  -d '{"token": "mock-invalid-limited-token"}' \
  -v

# Test Basic Authentication endpoint (will fail as expected with mock token)
curl -X POST http://localhost:5000/api/auth/login-facebook-basic \
  -H "Content-Type: application/json" \
  -d '{"token": "mock-invalid-access-token"}' \
  -v
```

## Expected Responses

### Successful Authentication
```json
{
  "token": "eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9...",
  "expiresAt": "2024-01-15T10:30:00Z"
}
```

### Failed Authentication
```json
{
  "error": "FacebookTokenInvalid",
  "message": "The provided Facebook token is invalid or expired"
}
```

## Facebook App Configuration

### Enable Limited Login

1. Go to [Facebook Developers Console](https://developers.facebook.com/apps/)
2. Create a new app or select existing app
3. Choose **"Authenticate and request data from users with Facebook Login"** use case
4. In the app dashboard, find **Facebook Login** in the left sidebar
5. Click **Settings** under Facebook Login
6. Scroll to **iOS** section and toggle **"Limited Login"** ON
7. Add your iOS Bundle ID: `com.yourcompany.carpool`
8. Save changes

### Required Backend Configuration

```json
{
  "FacebookApp": {
    "AppId": "your-facebook-app-id",
    "AppSecret": "your-facebook-app-secret"
  }
}
```

### iOS App Setup

In your iOS project's `Info.plist`:

```xml
<key>CFBundleURLTypes</key>
<array>
  <dict>
    <key>CFBundleURLName</key>
    <string></string>
    <key>CFBundleURLSchemes</key>
    <array>
      <string>fbYOUR_APP_ID</string>
    </array>
  </dict>
</array>
<key>FacebookAppID</key>
<string>YOUR_APP_ID</string>
<key>FacebookClientToken</key>
<string>YOUR_CLIENT_TOKEN</string>
<key>FacebookDisplayName</key>
<string>CarPool</string>
```

## Token Validation Details

The Limited Login token is a JWT that contains:
- **iss**: `https://limited.facebook.com`
- **aud**: Your Facebook App ID
- **sub**: User's Facebook ID (scoped to your app)
- **name**: User's display name
- **exp**: Token expiration timestamp

## Troubleshooting

### Common Issues

1. **Invalid Token Error**
   - Verify Facebook App ID matches in both client and server
   - Ensure Limited Login is enabled in Facebook Console
   - Check token hasn't expired

2. **JWKS Retrieval Failed**
   - Verify server has internet access
   - Check for proxy/firewall blocking Facebook endpoints

3. **User Creation Failed**
   - Check database connectivity
   - Verify UserInfo table schema supports nullable fields

### Debug Logging

Enable detailed logging in `appsettings.json`:

```json
{
  "Logging": {
    "LogLevel": {
      "Carpool.Infrastructure.Services.FacebookTokenValidator": "Debug"
    }
  }
}
```

## Security Considerations

- Limited Login tokens are JWT tokens, not traditional Facebook access tokens
- Tokens have shorter expiration times
- No additional Graph API access is possible with these tokens
- User data is minimal (ID + name only)

## Important Limitations

- **Limited Login only works on iOS/React Native** - not in web browsers
- **Development testing requires iOS simulator or device**
- **Cannot test Limited Login tokens through browser console/JavaScript**
- **Regular Facebook Login still works for web/Android platforms**

## Next Steps

After successful testing:
1. Implement Limited Login in your iOS app
2. Test the complete flow with iOS simulator/device
3. Deploy the updated backend to your staging environment
4. Consider hybrid approach: Limited Login for iOS, regular Facebook Login for web/Android
5. Submit for App Store review with privacy compliance documentation