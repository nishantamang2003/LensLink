<%@ Page Title="Photographer Dashboard" Language="C#" MasterPageFile="~/Photographer/PhotographerSite.Master" 
    AutoEventWireup="true" CodeBehind="Dashboard.aspx.cs" Inherits="LensLink_2.Photographer.Dashboard1" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <style>
        .dashboard-container {
            max-width: 1200px;
            margin: 20px auto;
            padding: 20px;
            font-family: 'Segoe UI', Tahoma, Geneva, Verdana, sans-serif;
        }
        
        .welcome-section {
            background: linear-gradient(135deg, #6B73FF 0%, #000DFF 100%);
            color: white;
            padding: 30px;
            border-radius: 10px;
            margin-bottom: 30px;
            box-shadow: 0 4px 15px rgba(0,0,0,0.1);
        }
        
        .verification-section {
            background: white;
            border-radius: 10px;
            padding: 25px;
            margin-bottom: 30px;
            box-shadow: 0 2px 10px rgba(0,0,0,0.1);
        }
        
        .verified {
            background: linear-gradient(135deg, #4facfe 0%, #00f2fe 100%);
            color: white;
        }
        
        .pending {
            background: linear-gradient(135deg, #f6d365 0%, #fda085 100%);
            color: white;
        }
        
        .not-verified {
            background: linear-gradient(135deg, #f093fb 0%, #f5576c 100%);
            color: white;
        }

        .rejected {
            background: linear-gradient(135deg, #ff6b6b 0%, #ee5a52 100%);
            color: white;
        }
        
        .stats-grid {
            display: grid;
            grid-template-columns: repeat(auto-fit, minmax(250px, 1fr));
            gap: 20px;
            margin-bottom: 30px;
        }
        
        .stat-card {
            background: white;
            border-radius: 10px;
            padding: 20px;
            text-align: center;
            box-shadow: 0 2px 10px rgba(0,0,0,0.1);
            transition: transform 0.3s ease;
        }
        
        .stat-card:hover {
            transform: translateY(-5px);
        }
        
        .stat-icon {
            font-size: 40px;
            margin-bottom: 15px;
        }
        
        .stat-value {
            font-size: 32px;
            font-weight: 700;
            margin: 10px 0;
        }
        
        .bookings-section {
            background: white;
            border-radius: 10px;
            padding: 25px;
            box-shadow: 0 2px 10px rgba(0,0,0,0.1);
        }
        
        .booking-item {
            padding: 15px 0;
            border-bottom: 1px solid #eee;
            display: flex;
            justify-content: space-between;
            align-items: center;
        }
        
        .booking-item:last-child {
            border-bottom: none;
        }
        
        .booking-status {
            padding: 5px 10px;
            border-radius: 20px;
            font-size: 12px;
            font-weight: 600;
        }
        
        .status-confirmed { background: #d4edda; color: #155724; }
        .status-completed { background: #cce5ff; color: #004085; }
        .status-pending { background: #fff3cd; color: #856404; }
        .status-cancelled { background: #f8d7da; color: #721c24; }
        
        .btn-verify {
            background: white;
            color: #000DFF;
            border: none;
            padding: 12px 25px;
            border-radius: 8px;
            font-weight: 600;
            cursor: pointer;
            transition: all 0.3s;
            font-size: 14px;
        }
        
        .btn-verify:hover {
            background: rgba(255,255,255,0.8);
            transform: translateY(-2px);
            box-shadow: 0 4px 15px rgba(0,0,0,0.2);
        }
        
        .btn-verify:active {
            transform: translateY(0);
        }

        /* Modal Styles */
        .modal-overlay {
            display: none;
            position: fixed;
            z-index: 1000;
            left: 0;
            top: 0;
            width: 100%;
            height: 100%;
            background-color: rgba(0,0,0,0.5);
            animation: fadeIn 0.3s;
            overflow-y: auto;
            padding: 20px 0;
        }

        .modal-content {
            position: relative;
            background-color: #fff;
            margin: 0 auto;
            padding: 0;
            border-radius: 15px;
            width: 90%;
            max-width: 500px;
            max-height: calc(100vh - 40px);
            box-shadow: 0 15px 35px rgba(0,0,0,0.1);
            animation: slideIn 0.3s;
            display: flex;
            flex-direction: column;
        }

        .modal-header {
            background: linear-gradient(135deg, #6B73FF 0%, #000DFF 100%);
            color: white;
            padding: 20px 25px;
            border-radius: 15px 15px 0 0;
            flex-shrink: 0;
        }

        .modal-header h3 {
            margin: 0;
            font-size: 20px;
        }

        .modal-body {
            padding: 25px;
            overflow-y: auto;
            flex: 1;
            max-height: calc(100vh - 200px);
        }

        .form-group {
            margin-bottom: 20px;
        }

        .form-group label {
            display: block;
            margin-bottom: 8px;
            font-weight: 600;
            color: #333;
        }

        .form-control {
            width: 100%;
            padding: 12px;
            border: 2px solid #e0e0e0;
            border-radius: 8px;
            font-size: 14px;
            transition: border-color 0.3s;
            box-sizing: border-box;
        }

        .form-control:focus {
            outline: none;
            border-color: #6B73FF;
        }

        .file-upload-area {
            border: 2px dashed #ccc;
            border-radius: 8px;
            padding: 30px;
            text-align: center;
            background: #f9f9f9;
            transition: all 0.3s;
            cursor: pointer;
        }

        .file-upload-area:hover {
            border-color: #6B73FF;
            background: #f0f2ff;
        }

        .file-upload-area.dragover {
            border-color: #6B73FF;
            background: #e8f2ff;
        }

        .upload-icon {
            font-size: 40px;
            color: #6B73FF;
            margin-bottom: 15px;
        }

        .modal-footer {
            padding: 20px 25px;
            border-top: 1px solid #eee;
            display: flex;
            justify-content: flex-end;
            gap: 10px;
            flex-shrink: 0;
            background: white;
            border-radius: 0 0 15px 15px;
        }

        .btn {
            padding: 10px 20px;
            border: none;
            border-radius: 6px;
            font-weight: 600;
            cursor: pointer;
            transition: all 0.3s;
            font-size: 14px;
        }

        .btn-primary {
            background: linear-gradient(135deg, #6B73FF 0%, #000DFF 100%);
            color: white;
        }

        .btn-primary:hover {
            transform: translateY(-2px);
            box-shadow: 0 5px 15px rgba(107, 115, 255, 0.3);
        }

        .btn-secondary {
            background: #6c757d;
            color: white;
        }

        .btn-secondary:hover {
            background: #5a6268;
        }

        .close-btn {
            position: absolute;
            right: 15px;
            top: 15px;
            color: white;
            font-size: 24px;
            cursor: pointer;
            background: none;
            border: none;
        }

        .close-btn:hover {
            opacity: 0.7;
        }

        /* Alert Styles */
        .alert {
            padding: 15px 20px;
            margin-bottom: 20px;
            border: none;
            border-radius: 8px;
            position: fixed;
            top: 20px;
            right: 20px;
            z-index: 9999;
            max-width: 400px;
            box-shadow: 0 4px 15px rgba(0,0,0,0.1);
            animation: slideInRight 0.3s;
        }
        
        .alert-success {
            color: #155724;
            background: linear-gradient(135deg, #d4edda 0%, #c3e6cb 100%);
        }
        
        .alert-warning {
            color: #856404;
            background: linear-gradient(135deg, #fff3cd 0%, #ffeaa7 100%);
        }
        
        .alert-danger {
            color: #721c24;
            background: linear-gradient(135deg, #f8d7da 0%, #f5c6cb 100%);
        }

        @keyframes fadeIn {
            from { opacity: 0; }
            to { opacity: 1; }
        }

        @keyframes slideIn {
            from { transform: translateY(-50px); opacity: 0; }
            to { transform: translateY(0); opacity: 1; }
        }

        @keyframes slideInRight {
            from { transform: translateX(100%); opacity: 0; }
            to { transform: translateX(0); opacity: 1; }
        }

        .file-name {
            margin-top: 10px;
            padding: 8px 12px;
            background: #e8f2ff;
            border-radius: 5px;
            font-size: 14px;
            color: #333;
            word-break: break-all;
        }

        /* Custom scrollbar for modal body */
        .modal-body::-webkit-scrollbar {
            width: 6px;
        }

        .modal-body::-webkit-scrollbar-track {
            background: #f1f1f1;
            border-radius: 3px;
        }

        .modal-body::-webkit-scrollbar-thumb {
            background: #6B73FF;
            border-radius: 3px;
        }

        .modal-body::-webkit-scrollbar-thumb:hover {
            background: #5a63ff;
        }

        @media (max-width: 768px) {
            .dashboard-container {
                padding: 10px;
            }
            
            .verification-section > div {
                flex-direction: column !important;
                text-align: center;
            }
            
            .btn-verify {
                margin-top: 15px;
                width: 100%;
            }

            .modal-overlay {
                padding: 10px 0;
            }

            .modal-content {
                width: 95%;
                max-height: calc(100vh - 20px);
            }

            .modal-body {
                max-height: calc(100vh - 160px);
                padding: 20px;
            }
        }
    </style>
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <div class="dashboard-container">
        <!-- Welcome Section -->
        <div class="welcome-section">
            <h1>📸 Photographer Dashboard</h1>
            <p>Welcome back, <asp:Literal ID="litPhotographerName" runat="server"></asp:Literal>!</p>
        </div>
        
        <!-- Verification Status -->
        <div class="verification-section" id="divVerificationStatus" runat="server">
            <div style="display: flex; justify-content: space-between; align-items: center;">
                <div>
                    <h3><span id="spanVerificationIcon" runat="server"></span> Account Verification</h3>
                    <p><asp:Literal ID="litVerificationMessage" runat="server"></asp:Literal></p>
                    <asp:Label ID="lblVerificationStatus" runat="server" CssClass="booking-status"></asp:Label>
                </div>
                <button type="button" id="btnRequestVerification" class="btn-verify" style="display: none;" onclick="openVerificationModal()">
                    Request Verification
                </button>
            </div>
        </div>
        
        <!-- Stats Grid -->
        <div class="stats-grid">
            <div class="stat-card">
                <div class="stat-icon">📅</div>
                <div class="stat-label">Total Bookings</div>
                <div class="stat-value"><asp:Literal ID="litTotalBookings" runat="server" Text="0"></asp:Literal></div>
            </div>
            <div class="stat-card">
                <div class="stat-icon">💰</div>
                <div class="stat-label">Total Earnings</div>
                <div class="stat-value"><asp:Literal ID="litTotalEarnings" runat="server" Text="$0.00"></asp:Literal></div>
            </div>
            <div class="stat-card">
                <div class="stat-icon">⭐</div>
                <div class="stat-label">Average Rating</div>
                <div class="stat-value"><asp:Literal ID="litAverageRating" runat="server" Text="0.0"></asp:Literal></div>
            </div>
            <div class="stat-card">
                <div class="stat-icon">📊</div>
                <div class="stat-label">This Month</div>
                <div class="stat-value"><asp:Literal ID="litThisMonthBookings" runat="server" Text="0"></asp:Literal></div>
            </div>
        </div>
        
        <!-- Recent Bookings -->
        <div class="bookings-section">
            <h3>🗓️ Recent Bookings</h3>
            <asp:Repeater ID="rptRecentBookings" runat="server">
                <ItemTemplate>
                    <div class="booking-item">
                        <div>
                            <strong><%# Eval("EventType") %></strong>
                            <p>Client: <%# Eval("ClientName") %> • Date: <%# Eval("EventDate", "{0:MMM dd, yyyy}") %> • Price: <%# Eval("FinalPrice", "{0:C}") %></p>
                        </div>
                        <span class='booking-status status-<%# Eval("Status").ToString().ToLower() %>'><%# Eval("Status") %></span>
                    </div>
                </ItemTemplate>
            </asp:Repeater>
            <asp:Panel ID="pnlNoBookings" runat="server" Visible="false">
                <p style="text-align: center; padding: 20px;">No bookings found. Start promoting your services!</p>
            </asp:Panel>
        </div>
    </div>

    <!-- Verification Modal -->
    <div id="verificationModal" class="modal-overlay">
        <div class="modal-content">
            <div class="modal-header">
                <h3>📋 Request Account Verification</h3>
                <button type="button" class="close-btn" onclick="closeVerificationModal()">&times;</button>
            </div>
            <asp:Panel ID="pnlVerificationForm" runat="server" DefaultButton="btnSubmitVerification">
                <div class="modal-body">
                    <div class="form-group">
                        <label for="txtPortfolioURL">Portfolio URL (Optional)</label>
                        <asp:TextBox ID="txtPortfolioURL" runat="server" CssClass="form-control" TextMode="Url" placeholder="https://your-portfolio-website.com"></asp:TextBox>
                        <small style="color: #666;">Share a link to your online portfolio or website</small>
                    </div>
                    
                    <div class="form-group">
                        <label for="fileDocumentUpload">Upload Verification Documents *</label>
                        <div class="file-upload-area" onclick="document.getElementById('<%= fileDocumentUpload.ClientID %>').click()">
                            <div class="upload-icon">📄</div>
                            <p><strong>Click to upload</strong> or drag and drop</p>
                            <p style="color: #666; font-size: 12px;">Upload your business license, ID, or certification (PDF, JPG, PNG - Max 5MB)</p>
                        </div>
                        <asp:FileUpload ID="fileDocumentUpload" runat="server" Style="display: none;" accept=".pdf,.jpg,.jpeg,.png" onchange="handleFileSelect(this)" />
                        <div id="fileName" class="file-name" style="display: none;"></div>
                        <asp:RequiredFieldValidator ID="rfvDocumentUpload" runat="server" ControlToValidate="fileDocumentUpload"
                            ErrorMessage="Please upload a verification document" Display="Dynamic" CssClass="text-danger" ValidationGroup="Verification" />
                    </div>
                </div>
                
                <div class="modal-footer">
                    <button type="button" class="btn btn-secondary" onclick="closeVerificationModal()">Cancel</button>
                    <asp:Button ID="btnSubmitVerification" runat="server" Text="📤 Submit Request" 
                        CssClass="btn btn-primary" OnClick="btnSubmitVerification_Click" ValidationGroup="Verification" />
                </div>
            </asp:Panel>
        </div>
    </div>

    <script type="text/javascript">
        function openVerificationModal() {
            document.getElementById('verificationModal').style.display = 'block';
            document.body.style.overflow = 'hidden';
        }

        function closeVerificationModal() {
            document.getElementById('verificationModal').style.display = 'none';
            document.body.style.overflow = 'auto';
            resetForm();
        }

        function resetForm() {
            document.getElementById('<%= txtPortfolioURL.ClientID %>').value = '';
            document.getElementById('<%= fileDocumentUpload.ClientID %>').value = '';
            document.getElementById('fileName').style.display = 'none';
        }

        function handleFileSelect(input) {
            const file = input.files[0];
            const fileNameDiv = document.getElementById('fileName');
            
            if (file) {
                // Validate file size (5MB max)
                if (file.size > 5 * 1024 * 1024) {
                    showAlert('File size must be less than 5MB', 'warning');
                    input.value = '';
                    fileNameDiv.style.display = 'none';
                    return;
                }
                
                fileNameDiv.innerHTML = `📄 ${file.name} (${(file.size / 1024 / 1024).toFixed(2)} MB)`;
                fileNameDiv.style.display = 'block';
            } else {
                fileNameDiv.style.display = 'none';
            }
        }

        function showAlert(message, type) {
            const alertDiv = document.createElement('div');
            alertDiv.className = `alert alert-${type}`;
            alertDiv.innerHTML = message;

            document.body.appendChild(alertDiv);

            setTimeout(() => {
                alertDiv.remove();
            }, 5000);
        }

        // Close modal when clicking outside
        window.onclick = function (event) {
            const modal = document.getElementById('verificationModal');
            if (event.target === modal) {
                closeVerificationModal();
            }
        }

        // Drag and drop functionality
        const fileUploadArea = document.querySelector('.file-upload-area');

        fileUploadArea.addEventListener('dragover', function (e) {
            e.preventDefault();
            this.classList.add('dragover');
        });

        fileUploadArea.addEventListener('dragleave', function (e) {
            e.preventDefault();
            this.classList.remove('dragover');
        });

        fileUploadArea.addEventListener('drop', function (e) {
            e.preventDefault();
            this.classList.remove('dragover');

            const files = e.dataTransfer.files;
            if (files.length > 0) {
                document.getElementById('<%= fileDocumentUpload.ClientID %>').files = files;
                handleFileSelect(document.getElementById('<%= fileDocumentUpload.ClientID %>'));
            }
        });

        // Function to show modal from server side
        function showVerificationModal() {
            openVerificationModal();
        }
    </script>
</asp:Content>