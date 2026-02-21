<%@ Page Title="Client Dashboard" Language="C#" MasterPageFile="~/Client/ClientSite.master" AutoEventWireup="true" CodeBehind="ClientProfile.aspx.cs" Inherits="LensLink_2.Client.ClientProfile" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <style>
        .profile-container {
            max-width: 1200px;
            margin: 0 auto;
            padding: 20px;
        }

        .profile-header {
            background: linear-gradient(135deg, #667eea 0%, #764ba2 100%);
            color: white;
            padding: 30px;
            border-radius: 10px;
            margin-bottom: 30px;
            text-align: center;
        }

        .profile-card {
            background: white;
            border-radius: 10px;
            box-shadow: 0 4px 6px rgba(0, 0, 0, 0.1);
            padding: 25px;
            margin-bottom: 25px;
        }

        .profile-section {
            margin-bottom: 30px;
        }

        .section-title {
            color: #333;
            border-bottom: 2px solid #667eea;
            padding-bottom: 10px;
            margin-bottom: 20px;
            font-size: 20px;
            font-weight: 600;
        }

        .info-row {
            display: flex;
            justify-content: space-between;
            align-items: center;
            padding: 12px 0;
            border-bottom: 1px solid #eee;
        }

        .info-row:last-child {
            border-bottom: none;
        }

        .info-label {
            font-weight: 600;
            color: #555;
            min-width: 150px;
        }

        .info-value {
            color: #333;
            text-align: right;
            flex-grow: 1;
        }

        .btn-edit {
            background: #667eea;
            color: white;
            border: none;
            padding: 10px 20px;
            border-radius: 5px;
            cursor: pointer;
            font-size: 14px;
            transition: background 0.3s;
            text-decoration: none;
            display: inline-block;
        }

        .btn-edit:hover {
            background: #5a6fd8;
            color: white;
            text-decoration: none;
        }

        .stats-grid {
            display: grid;
            grid-template-columns: repeat(auto-fit, minmax(200px, 1fr));
            gap: 20px;
            margin-top: 20px;
        }

        .stat-card {
            background: #f8f9ff;
            border: 1px solid #e0e6ff;
            border-radius: 8px;
            padding: 20px;
            text-align: center;
        }

        .stat-number {
            font-size: 28px;
            font-weight: bold;
            color: #667eea;
            display: block;
        }

        .stat-label {
            color: #666;
            font-size: 14px;
            margin-top: 5px;
        }

        .alert {
            padding: 15px;
            margin-bottom: 20px;
            border: 1px solid transparent;
            border-radius: 4px;
        }

        .alert-success {
            color: #155724;
            background-color: #d4edda;
            border-color: #c3e6cb;
        }

        .alert-info {
            color: #0c5460;
            background-color: #d1ecf1;
            border-color: #bee5eb;
        }

        .alert-danger {
            color: #721c24;
            background-color: #f8d7da;
            border-color: #f5c6cb;
        }

        .dashboard-actions {
            display: flex;
            justify-content: center;
            gap: 30px;
            margin-top: 20px;
            flex-wrap: wrap;
        }

        .dashboard-btn {
            background: #667eea;
            color: white;
            padding: 12px 24px;
            border: none;
            border-radius: 6px;
            text-decoration: none;
            font-weight: 500;
            transition: all 0.3s;
            display: inline-flex;
            align-items: center;
            gap: 8px;
            min-width: 160px;
            justify-content: center;
        }

        .dashboard-btn:hover {
            background: #5a6fd8;
            color: white;
            text-decoration: none;
            transform: translateY(-1px);
        }

        .dashboard-btn i {
            font-size: 16px;
        }

        .profile-incomplete {
            background: #fff3cd;
            border: 1px solid #ffeaa7;
            border-radius: 8px;
            padding: 15px;
            margin: 20px 0;
        }

        .profile-incomplete h6 {
            color: #856404;
            margin: 0 0 10px 0;
        }

        .profile-incomplete p {
            color: #856404;
            margin: 0;
        }

        /* Modal Styles */
        .modal-overlay {
            position: fixed;
            top: 0;
            left: 0;
            width: 100%;
            height: 100%;
            background-color: rgba(0, 0, 0, 0.5);
            z-index: 1000;
            display: none;
            align-items: center;
            justify-content: center;
        }

        .modal-content {
            background: white;
            border-radius: 12px;
            width: 90%;
            max-width: 600px;
            max-height: 90vh;
            overflow-y: auto;
            position: relative;
            box-shadow: 0 10px 25px rgba(0, 0, 0, 0.2);
        }

        .modal-header {
            background: linear-gradient(135deg, #667eea 0%, #764ba2 100%);
            color: white;
            padding: 20px;
            border-radius: 12px 12px 0 0;
            display: flex;
            justify-content: space-between;
            align-items: center;
        }

        .modal-header h2 {
            margin: 0;
            font-size: 24px;
        }

        .modal-close {
            background: none;
            border: none;
            color: white;
            font-size: 24px;
            cursor: pointer;
            padding: 5px;
            line-height: 1;
        }

        .modal-body {
            padding: 30px;
        }

        .form-group {
            margin-bottom: 20px;
        }

        .form-group label {
            display: block;
            margin-bottom: 5px;
            font-weight: 600;
            color: #333;
        }

        .form-control {
            width: 100%;
            padding: 10px 15px;
            border: 2px solid #e0e6ff;
            border-radius: 6px;
            font-size: 14px;
            transition: border-color 0.3s;
            box-sizing: border-box;
        }

        .form-control:focus {
            outline: none;
            border-color: #667eea;
        }

        .form-row {
            display: flex;
            gap: 15px;
        }

        .form-row .form-group {
            flex: 1;
        }

        .btn-primary {
            background: #667eea;
            color: white;
            border: none;
            padding: 12px 24px;
            border-radius: 6px;
            font-size: 16px;
            font-weight: 500;
            cursor: pointer;
            transition: background 0.3s;
        }

        .btn-primary:hover {
            background: #5a6fd8;
        }

        .btn-secondary {
            background: #6c757d;
            color: white;
            border: none;
            padding: 12px 24px;
            border-radius: 6px;
            font-size: 16px;
            font-weight: 500;
            cursor: pointer;
            transition: background 0.3s;
            margin-right: 10px;
        }

        .btn-secondary:hover {
            background: #5a6268;
        }

        .modal-footer {
            padding: 20px 30px;
            border-top: 1px solid #eee;
            display: flex;
            justify-content: flex-end;
            gap: 10px;
        }

        textarea.form-control {
            min-height: 100px;
            resize: vertical;
        }

        .loading {
            pointer-events: none;
            opacity: 0.6;
        }

        .loading::after {
            content: '';
            display: inline-block;
            width: 16px;
            height: 16px;
            border: 2px solid #fff;
            border-radius: 50%;
            border-top-color: transparent;
            animation: spin 1s linear infinite;
            margin-left: 10px;
        }

        @keyframes spin {
            to {
                transform: rotate(360deg);
            }
        }

        @media (max-width: 768px) {
            .dashboard-actions {
                gap: 15px;
            }
            
            .dashboard-btn {
                min-width: 140px;
                padding: 10px 15px;
            }
            
            .modal-content {
                width: 95%;
                margin: 20px 0;
            }

            .form-row {
                flex-direction: column;
                gap: 0;
            }

            .modal-footer {
                flex-direction: column;
            }

            .modal-footer button {
                width: 100%;
                margin: 5px 0;
            }
        }
    </style>
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">
    <div class="profile-container">
        <!-- Welcome Header -->
        <div class="profile-header">
            <h1>Welcome back, <asp:Label ID="lblUserName" runat="server" Text="User"></asp:Label>!</h1>
            <p>Manage your profile, view bookings, and connect with photographers</p>
            
            <!-- Dashboard Action Buttons -->
            <div class="dashboard-actions">
                <a href="MyBookings.aspx" class="dashboard-btn">
                    <i class="fas fa-calendar-alt"></i>My Bookings
                </a>
                <a href="FindPhotographers.aspx" class="dashboard-btn">
                    <i class="fas fa-search"></i>Find Photographers
                </a>
                <button type="button" class="dashboard-btn" onclick="openEditModal()">
                    <i class="fas fa-edit"></i>Edit Profile
                </button>
            </div>
        </div>

        <!-- Alert Messages -->
        <asp:Panel ID="pnlAlert" runat="server" Visible="false">
            <div class="alert alert-info">
                <asp:Label ID="lblAlert" runat="server"></asp:Label>
            </div>
        </asp:Panel>

        <!-- Account Info -->
        <div class="profile-card">
            <div class="profile-section">
                <h2 class="section-title">Account Information</h2>
                <div class="info-row">
                    <span class="info-label">Full Name:</span>
                    <span class="info-value"><asp:Label ID="lblFullName" runat="server" /></span>
                </div>
                <div class="info-row">
                    <span class="info-label">Email:</span>
                    <span class="info-value"><asp:Label ID="lblEmail" runat="server" /></span>
                </div>
                <div class="info-row">
                    <span class="info-label">Phone:</span>
                    <span class="info-value"><asp:Label ID="lblPhone" runat="server" /></span>
                </div>
                <div class="info-row">
                    <span class="info-label">User Type:</span>
                    <span class="info-value"><asp:Label ID="lblUserType" runat="server" /></span>
                </div>
                <div class="info-row">
                    <span class="info-label">Member Since:</span>
                    <span class="info-value"><asp:Label ID="lblMemberSince" runat="server" /></span>
                </div>
                <div class="info-row">
                    <span class="info-label">Last Login:</span>
                    <span class="info-value"><asp:Label ID="lblLastLogin" runat="server" /></span>
                </div>
                <div class="info-row">
                    <span class="info-label">Account Status:</span>
                    <span class="info-value"><asp:Label ID="lblAccountStatus" runat="server" /></span>
                </div>
            </div>
        </div>

        <!-- Company/Profile Info -->
        <asp:Panel ID="pnlCompanyInfo" runat="server" Visible="false" CssClass="profile-card">
            <div class="profile-section">
                <h2 class="section-title">Profile Details</h2>
                <div class="info-row">
                    <span class="info-label">Company Name:</span>
                    <span class="info-value"><asp:Label ID="lblCompanyName" runat="server" /></span>
                </div>
                <div class="info-row">
                    <span class="info-label">Address:</span>
                    <span class="info-value"><asp:Label ID="lblAddress" runat="server" /></span>
                </div>
                <div class="info-row">
                    <span class="info-label">City:</span>
                    <span class="info-value"><asp:Label ID="lblCity" runat="server" /></span>
                </div>
                <div class="info-row">
                    <span class="info-label">State/Province:</span>
                    <span class="info-value"><asp:Label ID="lblProvince" runat="server" /></span>
                </div>
                <div class="info-row">
                    <span class="info-label">Postal Code:</span>
                    <span class="info-value"><asp:Label ID="lblPostalCode" runat="server" /></span>
                </div>
            </div>
        </asp:Panel>

        <!-- Client Statistics -->
        <div class="profile-card">
            <div class="profile-section">
                <h2 class="section-title">Your Booking Statistics</h2>
                <div class="stats-grid">
                    <div class="stat-card">
                        <span class="stat-number"><asp:Label ID="lblTotalBookings" runat="server" Text="0"></asp:Label></span>
                        <div class="stat-label">Total Bookings</div>
                    </div>
                    <div class="stat-card">
                        <span class="stat-number"><asp:Label ID="lblActiveBookings" runat="server" Text="0"></asp:Label></span>
                        <div class="stat-label">Active Bookings</div>
                    </div>
                    <div class="stat-card">
                        <span class="stat-number"><asp:Label ID="lblCompletedBookings" runat="server" Text="0"></asp:Label></span>
                        <div class="stat-label">Completed Projects</div>
                    </div>
                    <div class="stat-card">
                        <span class="stat-number"><asp:Label ID="lblFavoritePhotographers" runat="server" Text="$0.00"></asp:Label></span>
                        <div class="stat-label">Total Spent</div>
                    </div>
                </div>
            </div>
        </div>

        <!-- Profile Completion Reminder -->
        <div class="profile-incomplete" id="profileIncompleteNotice" runat="server" visible="false">
            <h6><i class="fas fa-info-circle me-2"></i>Complete Your Profile</h6>
            <p>Complete your client profile to get better recommendations and improve your booking experience.</p>
            <button type="button" class="btn-edit mt-2" onclick="openEditModal()">Complete Profile</button>
        </div>
    </div>

    <!-- Edit Profile Modal -->
    <div id="editModal" class="modal-overlay">
        <div class="modal-content">
            <div class="modal-header">
                <h2>Edit Profile</h2>
                <button type="button" class="modal-close" onclick="closeEditModal()">&times;</button>
            </div>
            <div class="modal-body">
                <div class="form-row">
                    <div class="form-group">
                        <label for="txtFirstName">First Name</label>
                        <asp:TextBox ID="txtFirstName" runat="server" CssClass="form-control" placeholder="Enter first name"></asp:TextBox>
                    </div>
                    <div class="form-group">
                        <label for="txtLastName">Last Name</label>
                        <asp:TextBox ID="txtLastName" runat="server" CssClass="form-control" placeholder="Enter last name"></asp:TextBox>
                    </div>
                </div>
                
                <div class="form-group">
                    <label for="txtEmail">Email</label>
                    <asp:TextBox ID="txtEditEmail" runat="server" CssClass="form-control" TextMode="Email" placeholder="Enter email address"></asp:TextBox>
                </div>
                
                <div class="form-group">
                    <label for="txtPhone">Phone</label>
                    <asp:TextBox ID="txtEditPhone" runat="server" CssClass="form-control" placeholder="Enter phone number"></asp:TextBox>
                </div>
                
                <div class="form-group">
                    <label for="txtCompanyName">Company Name</label>
                    <asp:TextBox ID="txtCompanyName" runat="server" CssClass="form-control" placeholder="Enter company name (optional)"></asp:TextBox>
                </div>
                
                <div class="form-group">
                    <label for="txtAddress">Address</label>
                    <asp:TextBox ID="txtAddress" runat="server" CssClass="form-control" placeholder="Enter street address"></asp:TextBox>
                </div>
                
                <div class="form-row">
                    <div class="form-group">
                        <label for="txtCity">City</label>
                        <asp:TextBox ID="txtCity" runat="server" CssClass="form-control" placeholder="Enter city"></asp:TextBox>
                    </div>
                    <div class="form-group">
                        <label for="txtState">State/Province</label>
                        <asp:TextBox ID="txtState" runat="server" CssClass="form-control" placeholder="Enter state"></asp:TextBox>
                    </div>
                </div>
                
                <div class="form-group">
                    <label for="txtZipCode">Postal Code</label>
                    <asp:TextBox ID="txtZipCode" runat="server" CssClass="form-control" placeholder="Enter postal code"></asp:TextBox>
                </div>
                
                <div class="form-group">
                    <label for="txtBio">Bio</label>
                    <asp:TextBox ID="txtBio" runat="server" CssClass="form-control" TextMode="MultiLine" Rows="4" placeholder="Tell us about yourself or your company..."></asp:TextBox>
                </div>
            </div>
            <div class="modal-footer">
                <button type="button" class="btn-secondary" onclick="closeEditModal()">Cancel</button>
               <asp:Button ID="btnSaveProfile" runat="server" Text="Save Changes" CssClass="btn-primary" 
    OnClick="btnSaveProfile_Click" OnClientClick="return handleSaveButtonClick();" 
    UseSubmitBehavior="true" />
            </div>
        </div>
    </div>

    <script type="text/javascript">
        function openEditModal() {
            console.log('Opening edit modal');
            document.getElementById('editModal').style.display = 'flex';
            document.body.style.overflow = 'hidden';
        }

        function closeEditModal() {
            console.log('Closing edit modal');
            document.getElementById('editModal').style.display = 'none';
            document.body.style.overflow = 'auto';
        }

        function validateForm() {
            const firstName = document.getElementById('<%= txtFirstName.ClientID %>').value.trim();
            const lastName = document.getElementById('<%= txtLastName.ClientID %>').value.trim();
            const email = document.getElementById('<%= txtEditEmail.ClientID %>').value.trim();

            if (!firstName) {
                alert('Please enter your first name.');
                return false;
            }

            if (!lastName) {
                alert('Please enter your last name.');
                return false;
            }

            if (!email) {
                alert('Please enter your email address.');
                return false;
            }

            // Basic email validation
            const emailPattern = /^[^\s@]+@[^\s@]+\.[^\s@]+$/;
            if (!emailPattern.test(email)) {
                alert('Please enter a valid email address.');
                return false;
            }

            // Show loading state
            const saveBtn = document.getElementById('<%= btnSaveProfile.ClientID %>');
            saveBtn.classList.add('loading');
            saveBtn.disabled = true;

            return true;
        }

        // Close modal when clicking outside
        document.addEventListener('DOMContentLoaded', function () {
            const modal = document.getElementById('editModal');
            modal.addEventListener('click', function (e) {
                if (e.target === modal) {
                    closeEditModal();
                }
            });

            // Close modal with Escape key
            document.addEventListener('keydown', function (e) {
                if (e.key === 'Escape' && modal.style.display === 'flex') {
                    closeEditModal();
                }
            });
        });

        // Show modal if there's a postback error or success
    </script>
</asp:Content>