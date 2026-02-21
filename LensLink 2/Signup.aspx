<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Signup.aspx.cs" Inherits="LensLink_2.Signup" %>
<!DOCTYPE html>
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>Join LensLink - Professional Photography Network</title>
    <meta name="viewport" content="width=device-width, initial-scale=1.0">
    <link href="https://cdnjs.cloudflare.com/ajax/libs/font-awesome/6.4.0/css/all.min.css" rel="stylesheet">
    <style>
        * {
            margin: 0;
            padding: 0;
            box-sizing: border-box;
        }

        body {
            font-family: 'Inter', -apple-system, BlinkMacSystemFont, 'Segoe UI', Roboto, sans-serif;
            background: linear-gradient(135deg, #0c0e14 0%, #1a1d28 100%);
            min-height: 100vh;
            display: flex;
            align-items: center;
            justify-content: center;
            padding: 20px;
            position: relative;
            overflow-x: hidden;
            color: #e6e8f0;
        }

        body::before {
            content: '';
            position: absolute;
            top: 0;
            left: 0;
            right: 0;
            bottom: 0;
            background: url('data:image/svg+xml,<svg xmlns="http://www.w3.org/2000/svg" viewBox="0 0 100 100"><defs><pattern id="grain" width="100" height="100" patternUnits="userSpaceOnUse"><circle cx="25" cy="25" r="1" fill="rgba(255,255,255,0.05)"/><circle cx="75" cy="75" r="1" fill="rgba(255,255,255,0.05)"/><circle cx="50" cy="10" r="0.5" fill="rgba(255,255,255,0.03)"/><circle cx="90" cy="40" r="0.5" fill="rgba(255,255,255,0.03)"/><circle cx="10" cy="80" r="0.5" fill="rgba(255,255,255,0.03)"/></pattern></defs><rect width="100" height="100" fill="url(%23grain)"/></svg>');
            pointer-events: none;
        }

        .signup-container {
            background: rgba(22, 25, 36, 0.85);
            backdrop-filter: blur(20px);
            border-radius: 24px;
            box-shadow: 0 25px 50px rgba(0, 0, 0, 0.4), 0 0 0 1px rgba(255, 255, 255, 0.05);
            padding: 48px;
            width: 100%;
            max-width: 500px;
            position: relative;
            overflow: hidden;
            transition: all 0.3s ease;
            border: 1px solid rgba(255, 255, 255, 0.08);
        }

        .signup-container::before {
            content: '';
            position: absolute;
            top: 0;
            left: 0;
            right: 0;
            height: 4px;
            background: linear-gradient(90deg, #f97316, #ef4444, #fb923c, #f97316);
        }

        .brand-header {
            text-align: center;
            margin-bottom: 40px;
        }

        .brand-logo {
            width: 70px;
            height: 70px;
            background: linear-gradient(135deg, #f97316, #ef4444);
            border-radius: 18px;
            margin: 0 auto 20px;
            display: flex;
            align-items: center;
            justify-content: center;
            box-shadow: 0 8px 32px rgba(249, 115, 22, 0.3);
            position: relative;
            overflow: hidden;
        }

        .brand-logo::after {
            content: '';
            position: absolute;
            top: -50%;
            left: -50%;
            width: 200%;
            height: 200%;
            background: linear-gradient(rgba(255,255,255,0.2), rgba(255,255,255,0));
            transform: rotate(30deg);
        }

        .brand-logo i {
            font-size: 32px;
            color: white;
            z-index: 1;
        }

        .brand-title {
            font-size: 32px;
            font-weight: 700;
            color: #ffffff;
            margin-bottom: 8px;
            letter-spacing: -0.5px;
            background: linear-gradient(to right, #f97316, #ef4444);
            -webkit-background-clip: text;
            -webkit-text-fill-color: transparent;
        }

        .brand-subtitle {
            color: #a0aec0;
            font-size: 16px;
            font-weight: 400;
        }

        .form-group {
            margin-bottom: 24px;
            position: relative;
        }

        .form-row {
            display: flex;
            gap: 16px;
        }

        .form-row .form-group {
            flex: 1;
        }

        .form-label {
            display: block;
            font-size: 14px;
            font-weight: 600;
            color: #cbd5e0;
            margin-bottom: 8px;
            transition: color 0.2s ease;
        }

        .form-input {
            width: 100%;
            padding: 16px 20px;
            border: 1px solid rgba(255, 255, 255, 0.1);
            border-radius: 12px;
            font-size: 16px;
            background: rgba(15, 17, 26, 0.6);
            transition: all 0.3s ease;
            outline: none;
            color: #e6e8f0;
        }

        .form-input::placeholder {
            color: #718096;
        }

        .form-input:focus {
            border-color: #f97316;
            box-shadow: 0 0 0 3px rgba(249, 115, 22, 0.2);
            background: rgba(15, 17, 26, 0.8);
        }

        .form-select {
            width: 100%;
            padding: 16px 20px;
            border: 1px solid rgba(255, 255, 255, 0.1);
            border-radius: 12px;
            font-size: 16px;
            background: rgba(15, 17, 26, 0.6) url("data:image/svg+xml,%3csvg xmlns='http://www.w3.org/2000/svg' fill='none' viewBox='0 0 20 20'%3e%3cpath stroke='%23718096' stroke-linecap='round' stroke-linejoin='round' stroke-width='1.5' d='m6 8 4 4 4-4'/%3e%3c/svg%3e") no-repeat right 16px center / 16px;
            cursor: pointer;
            transition: all 0.3s ease;
            outline: none;
            appearance: none;
            color: #e6e8f0;
        }

        .form-select:focus {
            border-color: #f97316;
            box-shadow: 0 0 0 3px rgba(249, 115, 22, 0.2);
            background: rgba(15, 17, 26, 0.8) url("data:image/svg+xml,%3csvg xmlns='http://www.w3.org/2000/svg' fill='none' viewBox='0 0 20 20'%3e%3cpath stroke='%23f97316' stroke-linecap='round' stroke-linejoin='round' stroke-width='1.5' d='m6 8 4 4 4-4'/%3e%3c/svg%3e") no-repeat right 16px center / 16px;
        }

        .textarea {
            min-height: 100px;
            resize: vertical;
        }

        .role-specific-fields {
            overflow: hidden;
            transition: all 0.5s cubic-bezier(0.4, 0, 0.2, 1);
            opacity: 0;
            max-height: 0;
            transform: translateY(-20px);
        }

        .role-specific-fields.show {
            opacity: 1;
            max-height: 1000px;
            transform: translateY(0);
            padding-top: 24px;
        }

        .role-header {
            display: flex;
            align-items: center;
            gap: 12px;
            margin-bottom: 24px;
            padding: 16px 20px;
            background: linear-gradient(135deg, rgba(249, 115, 22, 0.15), rgba(239, 68, 68, 0.15));
            border-radius: 12px;
            border: 1px solid rgba(249, 115, 22, 0.2);
        }

        .role-icon {
            width: 40px;
            height: 40px;
            background: linear-gradient(135deg, #f97316, #ef4444);
            border-radius: 10px;
            display: flex;
            align-items: center;
            justify-content: center;
            color: white;
            font-size: 18px;
        }

        .role-title {
            font-size: 18px;
            font-weight: 600;
            color: #e6e8f0;
        }

        .submit-btn {
            width: 100%;
            padding: 18px;
            background: linear-gradient(135deg, #f97316 0%, #ef4444 100%);
            color: white;
            border: none;
            border-radius: 12px;
            font-size: 16px;
            font-weight: 600;
            cursor: pointer;
            transition: all 0.3s ease;
            position: relative;
            overflow: hidden;
            margin-top: 32px;
            letter-spacing: 0.5px;
        }

        .submit-btn::before {
            content: '';
            position: absolute;
            top: 0;
            left: -100%;
            width: 100%;
            height: 100%;
            background: linear-gradient(90deg, transparent, rgba(255, 255, 255, 0.2), transparent);
            transition: left 0.5s ease;
        }

        .submit-btn:hover::before {
            left: 100%;
        }

        .submit-btn:hover {
            transform: translateY(-2px);
            box-shadow: 0 12px 40px rgba(249, 115, 22, 0.4);
        }

        .submit-btn:active {
            transform: translateY(0);
        }

        .error-message {
            background: rgba(239, 68, 68, 0.15);
            border: 1px solid rgba(239, 68, 68, 0.2);
            color: #fc8181;
            padding: 16px;
            border-radius: 12px;
            margin-bottom: 24px;
            font-size: 14px;
            display: none;
        }

        .error-message.show {
            display: block;
            animation: slideIn 0.3s ease;
        }

        @keyframes slideIn {
            from {
                opacity: 0;
                transform: translateY(-10px);
            }
            to {
                opacity: 1;
                transform: translateY(0);
            }
        }

        .floating-elements {
            position: absolute;
            top: 0;
            left: 0;
            width: 100%;
            height: 100%;
            pointer-events: none;
            overflow: hidden;
        }

        .floating-element {
            position: absolute;
            background: rgba(249, 115, 22, 0.1);
            border-radius: 50%;
            animation: float 6s ease-in-out infinite;
        }

        .floating-element:nth-child(1) {
            width: 80px;
            height: 80px;
            top: 10%;
            left: 10%;
            animation-delay: -2s;
        }

        .floating-element:nth-child(2) {
            width: 60px;
            height: 60px;
            top: 70%;
            right: 10%;
            animation-delay: -4s;
        }

        .floating-element:nth-child(3) {
            width: 40px;
            height: 40px;
            top: 40%;
            left: 80%;
            animation-delay: -1s;
        }

        @keyframes float {
            0%, 100% {
                transform: translateY(0) rotate(0deg);
            }
            50% {
                transform: translateY(-20px) rotate(180deg);
            }
        }

        .login-link {
            color: #f97316;
            font-weight: 600;
            text-decoration: none;
            transition: color 0.3s ease, text-decoration 0.3s ease;
            display: inline-block;
            margin-top: 24px;
            text-align: center;
            width: 100%;
        }

        .login-link:hover {
            color: #fb923c;
            text-decoration: underline;
        }

        @media (max-width: 768px) {
            .signup-container {
                padding: 32px 24px;
                margin: 10px;
                border-radius: 20px;
            }

            .form-row {
                flex-direction: column;
                gap: 0;
            }

            .brand-title {
                font-size: 26px;
            }
            
            .brand-logo {
                width: 60px;
                height: 60px;
            }
            
            .brand-logo i {
                font-size: 26px;
            }
        }

        /* Hide ASP.NET controls styling */
        input[type="submit"] {
            display: none;
        }
        
        /* Animation for form elements */
        .form-group {
            animation: fadeIn 0.5s ease-out;
            animation-fill-mode: both;
        }
        
        .form-group:nth-child(1) { animation-delay: 0.1s; }
        .form-group:nth-child(2) { animation-delay: 0.2s; }
        .form-group:nth-child(3) { animation-delay: 0.3s; }
        .form-group:nth-child(4) { animation-delay: 0.4s; }
        .form-group:nth-child(5) { animation-delay: 0.5s; }
        
        @keyframes fadeIn {
            from {
                opacity: 0;
                transform: translateY(10px);
            }
            to {
                opacity: 1;
                transform: translateY(0);
            }
        }
    </style>
    <script type="text/javascript">
        function toggleForm() {
            var role = document.getElementById('<%= ddlRole.ClientID %>').value;
            var clientFields = document.getElementById('clientFields');
            var photographerFields = document.getElementById('photographerFields');

            // Hide both first
            clientFields.classList.remove('show');
            photographerFields.classList.remove('show');

            // Show the appropriate one with delay for smooth transition
            setTimeout(function () {
                if (role === "Client") {
                    clientFields.classList.add('show');
                } else if (role === "Photographer") {
                    photographerFields.classList.add('show');
                }
            }, 100);
        }

        // Add loading state to button
        function showLoading() {
            var btn = document.querySelector('.submit-btn');
            btn.innerHTML = '<i class="fas fa-spinner fa-spin"></i> Creating Account...';
            btn.disabled = true;
        }

        // Form validation
        function validateForm() {
            var email = document.getElementById('<%= txtEmail.ClientID %>').value;
            var password = document.getElementById('<%= txtPassword.ClientID %>').value;
            var firstName = document.getElementById('<%= txtFirstName.ClientID %>').value;
            var lastName = document.getElementById('<%= txtLastName.ClientID %>').value;
            var role = document.getElementById('<%= ddlRole.ClientID %>').value;

            if (!email || !password || !firstName || !lastName || !role) {
                showError('Please fill in all required fields.');
                return false;
            }

            if (!isValidEmail(email)) {
                showError('Please enter a valid email address.');
                return false;
            }

            if (password.length < 6) {
                showError('Password must be at least 6 characters long.');
                return false;
            }

            return true;
        }

        function isValidEmail(email) {
            var emailRegex = /^[^\s@]+@[^\s@]+\.[^\s@]+$/;
            return emailRegex.test(email);
        }

        function showError(message) {
            var errorDiv = document.querySelector('.error-message');
            errorDiv.textContent = message;
            errorDiv.classList.add('show');

            setTimeout(function () {
                errorDiv.classList.remove('show');
            }, 5000);
        }

        // Add floating animation on load
        window.addEventListener('load', function () {
            document.querySelector('.signup-container').style.animation = 'slideIn 0.6s ease-out';
        });
    </script>
</head>
<body>
    <div class="floating-elements">
        <div class="floating-element"></div>
        <div class="floating-element"></div>
        <div class="floating-element"></div>
    </div>
    
    <form id="form1" runat="server">
        <div class="signup-container">
            <div class="brand-header">
                <div class="brand-logo">
                    <i class="fas fa-camera"></i>
                </div>
                <h1 class="brand-title">Join LensLink</h1>
                <p class="brand-subtitle">Connect with photographers or find your next client</p>
            </div>

            <div class="error-message">
                <asp:Label ID="lblMessage" runat="server"></asp:Label>
            </div>

            <div class="form-row">
                <div class="form-group">
                    <label class="form-label">First Name *</label>
                    <asp:TextBox ID="txtFirstName" runat="server" CssClass="form-input" placeholder="Enter your first name" />
                </div>
                <div class="form-group">
                    <label class="form-label">Last Name *</label>
                    <asp:TextBox ID="txtLastName" runat="server" CssClass="form-input" placeholder="Enter your last name" />
                </div>
            </div>

            <div class="form-group">
                <label class="form-label">Email Address *</label>
                <asp:TextBox ID="txtEmail" runat="server" CssClass="form-input" placeholder="Enter your email address" />
            </div>

            <div class="form-row">
                <div class="form-group">
                    <label class="form-label">Password *</label>
                    <asp:TextBox ID="txtPassword" runat="server" TextMode="Password" CssClass="form-input" placeholder="Create a password" />
                </div>
                <div class="form-group">
                    <label class="form-label">Phone Number *</label>
                    <asp:TextBox ID="txtPhone" runat="server" CssClass="form-input" placeholder="Your phone number" />
                </div>
            </div>

            <div class="form-group">
                <label class="form-label">I am a... *</label>
                <asp:DropDownList ID="ddlRole" runat="server" CssClass="form-select" AutoPostBack="false" onchange="toggleForm()">
                    <asp:ListItem Text="Select your role" Value="" />
                    <asp:ListItem Text="Client" Value="Client" />
                    <asp:ListItem Text="Photographer" Value="Photographer" />
                </asp:DropDownList>
            </div>

            <div id="clientFields" class="role-specific-fields">
                <div class="role-header">
                    <div class="role-icon">
                        <i class="fas fa-building"></i>
                    </div>
                    <div class="role-title">Client Information</div>
                </div>
                
                <div class="form-group">
                    <label class="form-label">Company Name *</label>
                    <asp:TextBox ID="txtCompanyName" runat="server" CssClass="form-input" placeholder="Your company name" />
                </div>
                
                <div class="form-group">
                    <label class="form-label">Business Address *</label>
                    <asp:TextBox ID="txtClientAddress" runat="server" CssClass="form-input" placeholder="Street address" />
                </div>
                
                <div class="form-row">
                    <div class="form-group">
                        <label class="form-label">City *</label>
                        <asp:TextBox ID="txtClientCity" runat="server" CssClass="form-input" placeholder="City" />
                    </div>
                    <div class="form-group">
                        <label class="form-label">State *</label>
                        <asp:TextBox ID="txtClientState" runat="server" CssClass="form-input" placeholder="State" />
                    </div>
                    <div class="form-group">
                        <label class="form-label">ZIP Code *</label>
                        <asp:TextBox ID="txtClientZip" runat="server" CssClass="form-input" placeholder="ZIP" />
                    </div>
                </div>
            </div>

            <div id="photographerFields" class="role-specific-fields">
                <div class="role-header">
                    <div class="role-icon">
                        <i class="fas fa-camera-retro"></i>
                    </div>
                    <div class="role-title">Photographer Profile</div>
                </div>
                
                <div class="form-group">
                    <label class="form-label">Business Name *</label>
                    <asp:TextBox ID="txtBusinessName" runat="server" CssClass="form-input" placeholder="Your photography business name" />
                </div>
                
                <div class="form-group">
                    <label class="form-label">Professional Bio *</label>
                    <asp:TextBox ID="txtBio" runat="server" TextMode="MultiLine" CssClass="form-input textarea" placeholder="Tell clients about your photography style and experience..." />
                </div>
                
                <div class="form-group">
                    <label class="form-label">Years of Experience *</label>
                    <asp:TextBox ID="txtExperience" runat="server" CssClass="form-input" placeholder="e.g., 5" />
                </div>
                
                <div class="form-group">
                    <label class="form-label">Studio Address *</label>
                    <asp:TextBox ID="txtPhotographerAddress" runat="server" CssClass="form-input" placeholder="Street address" />
                </div>
                
                <div class="form-row">
                    <div class="form-group">
                        <label class="form-label">City *</label>
                        <asp:TextBox ID="txtPhotographerCity" runat="server" CssClass="form-input" placeholder="City" />
                    </div>
                    <div class="form-group">
                        <label class="form-label">State *</label>
                        <asp:TextBox ID="txtPhotographerState" runat="server" CssClass="form-input" placeholder="State" />
                    </div>
                    <div class="form-group">
                        <label class="form-label">ZIP Code *</label>
                        <asp:TextBox ID="txtPhotographerZip" runat="server" CssClass="form-input" placeholder="ZIP" />
                    </div>
                </div>
            </div>

            <button type="button" class="submit-btn" onclick="if(validateForm()) { showLoading(); document.getElementById('<%= btnRegister.ClientID %>').click(); }">
                <i class="fas fa-user-plus"></i> Create My Account
            </button>

            <a href="Login.aspx" class="login-link">Already have an account? Log in</a>

            <asp:Button ID="btnRegister" runat="server" Text="Register" OnClick="btnRegister_Click" style="display: none;" />
        </div>
    </form>
</body>
</html>