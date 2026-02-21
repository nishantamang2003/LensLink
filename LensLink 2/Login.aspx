<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Login.aspx.cs" Inherits="LensLink_2.Login" %>
<!DOCTYPE html>
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>Login - LensLink</title>
    <meta name="viewport" content="width=device-width, initial-scale=1.0">
    <style>
        /* RESET */
        * {
            margin: 0;
            padding: 0;
            box-sizing: border-box;
        }

        body {
            font-family: 'Inter', 'Segoe UI', sans-serif;
            background: #0d1117;
            min-height: 100vh;
            display: flex;
            align-items: center;
            justify-content: center;
            position: relative;
            overflow: hidden;
            color: #e6edf3;
        }

        /* Subtle gradient background */
        .bg-animation {
            position: absolute;
            inset: 0;
            background: radial-gradient(circle at top left, #1f2937, transparent 50%),
                        radial-gradient(circle at bottom right, #111827, transparent 50%);
            z-index: 0;
        }

        .login-container {
            background: #161b22;
            border: 1px solid #30363d;
            border-radius: 20px;
            padding: 50px 40px;
            width: 100%;
            max-width: 460px;
            position: relative;
            z-index: 1;
            box-shadow: 0 8px 24px rgba(0, 0, 0, 0.6);
            animation: fadeInUp 0.7s ease;
        }

        .login-container::before {
            content: '';
            position: absolute;
            top: 0;
            left: 0;
            right: 0;
            height: 3px;
            background: linear-gradient(90deg, #f97316, #ef4444, #fb923c);
            border-radius: 20px 20px 0 0;
        }

        .brand-section {
            text-align: center;
            margin-bottom: 40px;
        }

        .brand-title {
            font-size: 34px;
            font-weight: 700;
            color: #ffffff;
            margin-bottom: 8px;
        }

        .brand-subtitle {
            color: #9ca3af;
            font-size: 16px;
        }

        .form-section {
            margin-bottom: 30px;
        }

        .input-group {
            margin-bottom: 28px;
        }

        .input-label {
            display: block;
            font-size: 14px;
            font-weight: 600;
            margin-bottom: 10px;
            color: #c9d1d9;
        }

        .input-wrapper {
            position: relative;
        }

        .form-control {
            width: 100%;
            padding: 14px 18px;
            padding-right: 48px; /* Added space for the eye button */
            border-radius: 12px;
            background: #0d1117;
            border: 1px solid #30363d;
            color: #e6edf3;
            font-size: 15px;
            transition: all 0.25s ease;
        }

        .form-control::placeholder {
            color: #6b7280;
        }

        .form-control:focus {
            border-color: #f97316;
            box-shadow: 0 0 0 3px rgba(249, 115, 22, 0.25);
            outline: none;
            background: #111827;
        }

        .password-toggle {
            position: absolute;
            right: 14px;
            top: 50%;
            transform: translateY(-50%);
            background: none;
            border: none;
            color: #9ca3af;
            cursor: pointer;
            width: 24px;
            height: 24px;
            display: flex;
            align-items: center;
            justify-content: center;
            transition: color 0.25s ease;
            padding: 0;
        }

        .password-toggle:hover {
            color: #e6edf3;
        }

        .password-toggle svg {
            width: 100%;
            height: 100%;
            fill: currentColor;
        }

        .login-btn {
            width: 100%;
            padding: 16px;
            border-radius: 12px;
            border: none;
            font-size: 16px;
            font-weight: 600;
            background: linear-gradient(135deg, #f97316, #ef4444);
            color: #fff;
            cursor: pointer;
            transition: transform 0.2s ease, box-shadow 0.2s ease;
            box-shadow: 0 6px 16px rgba(249, 115, 22, 0.4);
        }

        .login-btn:hover {
            transform: translateY(-2px);
            box-shadow: 0 10px 24px rgba(249, 115, 22, 0.5);
        }

        .login-btn:active {
            transform: translateY(0);
            box-shadow: 0 6px 16px rgba(249, 115, 22, 0.4);
        }

        .loading-spinner {
            display: none;
            width: 24px;
            height: 24px;
            margin: 12px auto;
            border: 3px solid rgba(255, 255, 255, 0.2);
            border-top: 3px solid #fff;
            border-radius: 50%;
            animation: spin 1s linear infinite;
        }

        @keyframes spin {
            100% { transform: rotate(360deg); }
        }

        .message-alert {
            margin-bottom: 20px;
            padding: 14px 16px;
            border-radius: 10px;
            font-size: 14px;
            font-weight: 500;
            display: none;
        }

        .message-error {
            background: rgba(239, 68, 68, 0.15);
            border: 1px solid rgba(239, 68, 68, 0.4);
            color: #f87171;
            display: block;
        }

        .message-success {
            background: rgba(34, 197, 94, 0.15);
            border: 1px solid rgba(34, 197, 94, 0.4);
            color: #4ade80;
            display: block;
        }

        .divider {
            display: flex;
            align-items: center;
            margin: 30px 0 24px;
            font-size: 13px;
            color: #6b7280;
        }

        .divider::before,
        .divider::after {
            content: '';
            flex: 1;
            height: 1px;
            background: #30363d;
        }

        .divider span {
            padding: 0 10px;
        }

        .signup-section {
            text-align: center;
        }

        .signup-text {
            font-size: 14px;
            color: #9ca3af;
        }

        .signup-link {
            color: #f97316;
            font-weight: 600;
            text-decoration: none;
            margin-left: 4px;
            transition: color 0.25s ease;
        }

        .signup-link:hover {
            color: #fb923c;
        }

        @media (max-width: 600px) {
            .login-container {
                margin: 20px;
                padding: 40px 30px;
            }

            .brand-title {
                font-size: 28px;
            }

            .login-btn {
                padding: 14px;
                font-size: 15px;
            }
        }

        @keyframes fadeInUp {
            from { opacity: 0; transform: translateY(25px); }
            to { opacity: 1; transform: translateY(0); }
        }
    </style>
</head>
<body>
    <div class="bg-animation"></div>
    
    <form id="form1" runat="server">
        <div class="login-container">
            <div class="brand-section">
                <h1 class="brand-title">LensLink</h1>
                <p class="brand-subtitle">Your Vision, Our Mission</p>
            </div>
            
            <div class="form-section">
                <div class="message-alert" id="messageAlert">
                    <asp:Label ID="lblLoginMessage" runat="server" Text=""></asp:Label>
                </div>
                
                <div class="input-group">
                    <label class="input-label">Email Address</label>
                    <div class="input-wrapper">
                        <asp:TextBox ID="txtLoginEmail" runat="server" 
                            CssClass="form-control" 
                            TextMode="Email" 
                            placeholder="Enter your email address" 
                            required="true">
                        </asp:TextBox>
                    </div>
                </div>
                
                <div class="input-group">
                    <label class="input-label">Password</label>
                    <div class="input-wrapper">
                        <asp:TextBox ID="txtLoginPassword" runat="server" 
                            CssClass="form-control" 
                            TextMode="Password" 
                            placeholder="Enter your password" 
                            required="true">
                        </asp:TextBox>
                        <button type="button" class="password-toggle" onclick="togglePassword()" tabindex="-1" aria-label="Toggle password visibility">
                            <svg id="eyeIcon" xmlns="http://www.w3.org/2000/svg" viewBox="0 0 24 24">
                                <!-- Closed eye (default) -->
                                <path id="eyeClosed" d="M11.83,9L15,12.16C15,12.11 15,12.05 15,12A3,3 0 0,0 12,9C11.94,9 11.89,9 11.83,9M7.53,9.8L9.08,11.35C9.03,11.56 9,11.77 9,12A3,3 0 0,0 12,15C12.22,15 12.44,14.97 12.65,14.92L14.2,16.47C13.53,16.8 12.79,17 12,17A5,5 0 0,1 7,12C7,11.21 7.2,10.47 7.53,9.8M2,4.27L4.28,6.55L4.73,7C3.08,8.3 1.78,10 1,12C2.73,16.39 7,19.5 12,19.5C13.55,19.5 15.03,19.2 16.38,18.66L16.81,19.08L19.73,22L21,20.73L3.27,3M12,7A5,5 0 0,1 17,12C17,12.64 16.87,13.26 16.64,13.82L19.57,16.75C21.07,15.5 22.27,13.86 23,12C21.27,7.61 17,4.5 12,4.5C10.6,4.5 9.26,4.75 8,5.2L10.17,7.35C10.74,7.13 11.35,7 12,7Z" style="display: none;"/>
                                <!-- Open eye -->
                                <path id="eyeOpen" d="M12,9A3,3 0 0,0 9,12A3,3 0 0,0 12,15A3,3 0 0,0 15,12A3,3 0 0,0 12,9M12,17A5,5 0 0,1 7,12A5,5 0 0,1 12,7A5,5 0 0,1 17,12A5,5 0 0,1 12,17M12,4.5C7,4.5 2.73,7.61 1,12C2.73,16.39 7,19.5 12,19.5C17,19.5 21.27,16.39 23,12C21.27,7.61 17,4.5 12,4.5Z"/>
                            </svg>
                        </button>
                    </div>
                </div>
                
                <asp:Button ID="btnLogin" runat="server" 
                    CssClass="login-btn" 
                    Text="Sign In" 
                    OnClick="btnLogin_Click" 
                    OnClientClick="return handleLogin();" />
                
                <div class="loading-spinner" id="loadingSpinner"></div>
            </div>
            
            <div class="divider">
                <span>New to LensLink?</span>
            </div>
            
            <div class="signup-section">
                <p class="signup-text">
                    Don't have an account? 
                    <a href="Signup.aspx" class="signup-link">Create one here</a>
                </p>
            </div>
        </div>
    </form>

    <script>
        function togglePassword() {
            const passwordField = document.getElementById('<%= txtLoginPassword.ClientID %>');
            const eyeOpen = document.getElementById('eyeOpen');
            const eyeClosed = document.getElementById('eyeClosed');

            if (passwordField.type === 'password') {
                passwordField.type = 'text';
                eyeOpen.style.display = 'none';
                eyeClosed.style.display = 'block';
            } else {
                passwordField.type = 'password';
                eyeOpen.style.display = 'block';
                eyeClosed.style.display = 'none';
            }
        }

        function handleLogin() {
            const loginBtn = document.querySelector('.login-btn');
            const loadingSpinner = document.getElementById('loadingSpinner');
            loginBtn.style.display = 'none';
            loadingSpinner.style.display = 'block';
            return true;
        }

        window.onload = function () {
            const messageLabel = document.getElementById('<%= lblLoginMessage.ClientID %>');
            const messageAlert = document.getElementById('messageAlert');
            const loginBtn = document.querySelector('.login-btn');
            const loadingSpinner = document.getElementById('loadingSpinner');

            if (messageLabel && messageLabel.innerText.trim() !== '') {
                const messageText = messageLabel.innerText.toLowerCase();

                if (messageText.includes('error') ||
                    messageText.includes('invalid') ||
                    messageText.includes('incorrect') ||
                    messageText.includes('failed')) {
                    messageAlert.className = 'message-alert message-error';
                } else {
                    messageAlert.className = 'message-alert message-success';
                }

                loginBtn.style.display = 'block';
                loadingSpinner.style.display = 'none';
            }
        };
    </script>
</body>
</html>