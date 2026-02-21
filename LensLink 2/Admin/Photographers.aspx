<%@ Page Title="Photographers" Language="C#" MasterPageFile="~/Admin/AdminSite.Master" AutoEventWireup="true" CodeBehind="Photographers.aspx.cs" Inherits="LensLink_2.Admin.Photographers" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <style>
        .gridview {
            width: 100%;
            border-collapse: collapse;
            margin-top: 20px;
        }
        .gridview th {
            background-color: #2c3e50;
            color: white;
            padding: 12px;
            text-align: left;
        }
        .gridview td {
            padding: 10px;
            border-bottom: 1px solid #ddd;
        }
        .gridview tr:nth-child(even) {
            background-color: #f9f9f9;
        }
        .gridview tr:hover {
            background-color: #f1f1f1;
        }
        .btn {
            background-color: #2c3e50;
            color: white;
            padding: 6px 12px;
            border: none;
            border-radius: 4px;
            cursor: pointer;
            margin-right: 5px;
            text-decoration: none;
            display: inline-block;
            font-size: 12px;
        }
        .btn:hover {
            background-color: #1a252f;
        }
        .btn-success {
            background-color: #27ae60;
        }
        .btn-success:hover {
            background-color: #219a52;
        }
        .btn-danger {
            background-color: #e74c3c;
        }
        .btn-danger:hover {
            background-color: #c0392b;
        }
        .btn-sm {
            padding: 4px 8px;
            font-size: 11px;
        }
        .status-verified {
            color: #27ae60;
            font-weight: bold;
        }
        .status-pending {
            color: #f39c12;
            font-weight: bold;
        }
        .status-rejected {
            color: #e74c3c;
            font-weight: bold;
        }
        .status-unverified {
            color: #7f8c8d;
        }
        .filter-tabs {
            margin-bottom: 20px;
            display: flex;
            flex-wrap: wrap;
            gap: 5px;
        }
        .filter-tab {
            background-color: #ecf0f1;
            color: #2c3e50;
            padding: 8px 16px;
            border: none;
            border-radius: 4px;
            cursor: pointer;
            transition: all 0.3s;
        }
        .filter-tab.active {
            background-color: #2c3e50;
            color: white;
        }
        .search-container {
            margin-bottom: 20px;
            display: flex;
            gap: 10px;
        }
        .search-container input[type="text"] {
            padding: 8px;
            border: 1px solid #ddd;
            border-radius: 4px;
            width: 300px;
        }
        .no-records {
            text-align: center;
            padding: 20px;
            color: #7f8c8d;
            font-style: italic;
        }

        /* Modal Styles */
        .modal-overlay {
            position: fixed;
            top: 0;
            left: 0;
            width: 100%;
            height: 100%;
            background-color: rgba(0,0,0,0.5);
            z-index: 1000;
            display: flex;
            align-items: center;
            justify-content: center;
        }
        .modal-content {
            background-color: white;
            padding: 25px;
            border-radius: 8px;
            width: 90%;
            max-width: 500px;
            box-shadow: 0 4px 6px rgba(0, 0, 0, 0.1);
        }
        .modal-header {
            margin-bottom: 20px;
            padding-bottom: 10px;
            border-bottom: 1px solid #eee;
        }
        .modal-header h3 {
            margin: 0;
            color: #2c3e50;
        }
        .modal-body {
            margin-bottom: 20px;
        }
        .modal-footer {
            display: flex;
            gap: 10px;
            justify-content: flex-end;
        }
        .form-control {
            width: 100%;
            padding: 10px;
            border: 1px solid #ddd;
            border-radius: 4px;
            font-family: inherit;
            font-size: 14px;
        }
        .verification-details {
            background-color: #f8f9fa;
            border-radius: 4px;
            padding: 15px;
            margin-bottom: 15px;
        }
        .verification-details h4 {
            margin: 0 0 10px 0;
            color: #2c3e50;
            font-size: 16px;
        }
        .verification-details p {
            margin: 5px 0;
            color: #555;
        }
        .verification-details a {
            color: #3498db;
            text-decoration: none;
        }
        .verification-details a:hover {
            text-decoration: underline;
        }
        .alert {
            padding: 12px;
            border-radius: 4px;
            margin-bottom: 20px;
        }
        .alert-info {
            background-color: #d1ecf1;
            color: #0c5460;
            border: 1px solid #bee5eb;
        }
        .badge {
            padding: 4px 8px;
            border-radius: 12px;
            font-size: 11px;
            font-weight: bold;
        }
        .badge-success {
            background-color: #28a745;
            color: white;
        }
          /* Verification View Modal */
    .view-modal-overlay {
        position: fixed;
        top: 0;
        left: 0;
        width: 100%;
        height: 100%;
        background-color: rgba(0, 0, 0, 0.7);
        z-index: 1001;
        display: none;
        align-items: center;
        justify-content: center;
    }

    .view-modal-content {
        background: white;
        border-radius: 12px;
        width: 90%;
        max-width: 800px;
        max-height: 90vh;
        overflow-y: auto;
        box-shadow: 0 20px 40px rgba(0, 0, 0, 0.3);
    }

    .view-modal-header {
        background: linear-gradient(135deg, #2c3e50, #34495e);
        color: white;
        padding: 20px;
        border-radius: 12px 12px 0 0;
        display: flex;
        justify-content: space-between;
        align-items: center;
    }

    .view-modal-body {
        padding: 25px;
    }

    .request-info {
        background: #f8f9fa;
        border-radius: 8px;
        padding: 20px;
        margin-bottom: 20px;
        border-left: 4px solid #2c3e50;
    }

    .info-row {
        display: flex;
        margin-bottom: 12px;
        align-items: center;
    }

    .info-label {
        font-weight: 600;
        color: #555;
        width: 140px;
        flex-shrink: 0;
    }

    .info-value {
        color: #333;
        flex: 1;
    }

    .document-section {
        margin: 20px 0;
        padding: 15px;
        border: 2px dashed #ddd;
        border-radius: 8px;
        text-align: center;
    }

    .document-section h5 {
        margin: 0 0 15px 0;
        color: #2c3e50;
    }

    .view-btn {
        background: #3498db;
        color: white;
        padding: 10px 20px;
        border: none;
        border-radius: 6px;
        text-decoration: none;
        display: inline-block;
        margin: 5px;
        cursor: pointer;
        transition: background-color 0.3s;
    }

    .view-btn:hover {
        background: #2980b9;
        text-decoration: none;
        color: white;
    }

    .portfolio-btn {
        background: #9b59b6;
    }

    .portfolio-btn:hover {
        background: #8e44ad;
    }

    .document-preview {
        margin-top: 15px;
        border: 1px solid #ddd;
        border-radius: 8px;
        overflow: hidden;
        max-height: 400px;
    }

    .document-preview iframe {
        width: 100%;
        height: 400px;
        border: none;
    }

    .document-preview img {
        width: 100%;
        height: auto;
        max-height: 400px;
        object-fit: contain;
    }
    </style>
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <h2>Photographers Management</h2>
    
    <!-- Filter Tabs -->
    <div class="filter-tabs">
        <asp:Button ID="btnAllPhotographers" runat="server" Text="All Photographers" CssClass="filter-tab active" OnClick="btnAllPhotographers_Click" />
        <asp:Button ID="btnPendingVerification" runat="server" Text="Pending Verification" CssClass="filter-tab" OnClick="btnPendingVerification_Click" />
        <asp:Button ID="btnVerified" runat="server" Text="Verified" CssClass="filter-tab" OnClick="btnVerified_Click" />
        <asp:Button ID="btnRejected" runat="server" Text="Rejected" CssClass="filter-tab" OnClick="btnRejected_Click" />
        <asp:Button ID="btnUnverified" runat="server" Text="Unverified" CssClass="filter-tab" OnClick="btnUnverified_Click" />
    </div>

    <!-- Search -->
    <div class="search-container">
        <asp:TextBox ID="txtSearch" runat="server" Width="300px" Placeholder="Search by name, email, business name, or phone" />
        <asp:Button ID="btnSearch" runat="server" Text="Search" CssClass="btn" OnClick="btnSearch_Click" />
        <asp:Button ID="btnClear" runat="server" Text="Clear" CssClass="btn btn-danger" OnClick="btnClear_Click" />
    </div>

    <!-- Pending Verification Requests Panel -->
    <asp:Panel ID="pnlPendingVerifications" runat="server" Visible="false">
        <h3 style="color: #f39c12; margin-bottom: 15px;">⏳ Pending Verification Requests</h3>
        <asp:GridView ID="gvPendingVerifications" runat="server" AutoGenerateColumns="false" 
                      CssClass="gridview" OnRowDataBound="gvPendingVerifications_RowDataBound">
            <Columns>
                <asp:BoundField DataField="PhotographerName" HeaderText="Photographer Name" />
                <asp:BoundField DataField="BusinessName" HeaderText="Business Name" />
                <asp:BoundField DataField="RequestDate" HeaderText="Request Date" DataFormatString="{0:MMM dd, yyyy}" />
                <asp:TemplateField HeaderText="Portfolio">
                    <ItemTemplate>
                        <asp:HyperLink ID="lnkPortfolio" runat="server" 
                                       NavigateUrl='<%# Eval("PortfolioURL") %>' 
                                       Text="View Portfolio" Target="_blank" 
                                       Visible='<%# !string.IsNullOrEmpty(Eval("PortfolioURL").ToString()) %>'
                                       CssClass="btn btn-sm" />
                    </ItemTemplate>
                </asp:TemplateField>
                <asp:TemplateField HeaderText="Document">
                    <ItemTemplate>
                        <asp:HyperLink ID="lnkDocument" runat="server" 
                                       NavigateUrl='<%# "~/" + Eval("DocumentPath") %>' 
                                       Text="View Document" Target="_blank"
                                       CssClass="btn btn-sm" />
                    </ItemTemplate>
                </asp:TemplateField>
              <asp:TemplateField HeaderText="Action">
    <ItemTemplate>
        <div><%# GetActionButtonsTemplate(Eval("IsVerified"), Eval("RequestStatus"), Eval("PhotographerID"), Eval("RequestID")) %></div>
    </ItemTemplate>
</asp:TemplateField>
            </Columns>
            <EmptyDataTemplate>
                <div class="alert alert-info">No pending verification requests.</div>
            </EmptyDataTemplate>
        </asp:GridView>
    </asp:Panel>

    <!-- Verified Photographers Panel -->
    <asp:Panel ID="pnlVerifiedPhotographers" runat="server" Visible="false">
        <h3 style="color: #27ae60; margin-bottom: 15px;">✅ Verified Photographers</h3>
        <asp:GridView ID="gvVerifiedPhotographers" runat="server" AutoGenerateColumns="false" 
                      CssClass="gridview">
            <Columns>
                <asp:BoundField DataField="PhotographerName" HeaderText="Photographer Name" />
                <asp:BoundField DataField="BusinessName" HeaderText="Business Name" />
                <asp:BoundField DataField="VerificationDate" HeaderText="Verified Date" DataFormatString="{0:MMM dd, yyyy}" />
                <asp:TemplateField HeaderText="Portfolio">
                    <ItemTemplate>
                        <asp:HyperLink ID="lnkVerifiedPortfolio" runat="server" 
                                       NavigateUrl='<%# Eval("PortfolioURL") %>' 
                                       Text="View Portfolio" Target="_blank" 
                                       Visible='<%# !string.IsNullOrEmpty(Eval("PortfolioURL").ToString()) %>'
                                       CssClass="btn btn-sm" />
                    </ItemTemplate>
                </asp:TemplateField>
                <asp:TemplateField HeaderText="Status">
                    <ItemTemplate>
                        <span class="badge badge-success">Verified</span>
                    </ItemTemplate>
                </asp:TemplateField>
            </Columns>
            <EmptyDataTemplate>
                <div class="alert alert-info">No verified photographers yet.</div>
            </EmptyDataTemplate>
        </asp:GridView>
    </asp:Panel>

    <!-- Main Photographers Grid -->
    <asp:Panel ID="pnlMainGrid" runat="server">
        <asp:GridView ID="GridViewPhotographers" runat="server" AutoGenerateColumns="False"
            CssClass="gridview" OnRowCommand="GridViewPhotographers_RowCommand" 
            EmptyDataText="No photographers found matching your criteria." 
            EmptyDataRowStyle-CssClass="no-records">
            <Columns>
                <asp:BoundField DataField="FullName" HeaderText="Name" />
                <asp:BoundField DataField="Email" HeaderText="Email" />
                <asp:BoundField DataField="PhoneNumber" HeaderText="Phone" />
                <asp:BoundField DataField="BusinessName" HeaderText="Business Name" />
                <asp:BoundField DataField="AvailabilityStatus" HeaderText="Availability" />
                <asp:BoundField DataField="RequestDate" HeaderText="Request Date" DataFormatString="{0:MMM dd, yyyy}" />

                <asp:TemplateField HeaderText="Status">
                    <ItemTemplate>
                        <span class='<%# GetVerificationStatusClass(Eval("IsVerified"), Eval("RequestStatus")) %>'>
                            <%# GetVerificationStatusText(Eval("IsVerified"), Eval("RequestStatus")) %>
                        </span>
                    </ItemTemplate>
                </asp:TemplateField>

                <asp:TemplateField HeaderText="Action">
                    <ItemTemplate>
                        <%# GetActionButtonsTemplate(Eval("IsVerified"), Eval("RequestStatus"), Eval("PhotographerID"), Eval("RequestID")) %>
                    </ItemTemplate>
                </asp:TemplateField>
            </Columns>
        </asp:GridView>
    </asp:Panel>

    <!-- Hidden fields for postback -->
    <asp:HiddenField ID="hfPhotographerID" runat="server" />
    <asp:HiddenField ID="hfRequestID" runat="server" />
    <asp:HiddenField ID="hfRejectionReason" runat="server" />
    <asp:Button ID="btnHiddenVerify" runat="server" style="display: none;" OnClick="btnHiddenVerify_Click" />
    <asp:Button ID="btnHiddenReject" runat="server" style="display: none;" OnClick="btnHiddenReject_Click" />

    <!-- Rejection Modal -->
    <asp:Panel ID="pnlRejectionModal" runat="server" Visible="false" CssClass="modal-overlay">
        <div class="modal-content">
            <div class="modal-header">
                <h3>Reject Verification Request</h3>
            </div>
            
            <!-- Verification Details Display -->
            <asp:Panel ID="pnlVerificationDetails" runat="server" CssClass="verification-details">
                <h4>Request Details</h4>
                <p><strong>Photographer:</strong> <asp:Label ID="lblPhotographerName" runat="server"></asp:Label></p>
                <p><strong>Business Name:</strong> <asp:Label ID="lblBusinessName" runat="server"></asp:Label></p>
                <p><strong>Request Date:</strong> <asp:Label ID="lblRequestDate" runat="server"></asp:Label></p>
                <p><strong>Portfolio:</strong> 
                    <asp:HyperLink ID="lnkModalPortfolio" runat="server" Target="_blank" Text="View Portfolio" />
                </p>
                <p><strong>Document:</strong> 
                    <asp:HyperLink ID="lnkModalDocument" runat="server" Target="_blank" Text="View Document" />
                </p>
            </asp:Panel>

            <div class="modal-body">
                <p><strong>Please provide a reason for rejection:</strong></p>
                <asp:TextBox ID="txtRejectionReason" runat="server" TextMode="MultiLine" 
                             Rows="4" CssClass="form-control" 
                             Placeholder="Enter detailed reason for rejection..."></asp:TextBox>
            </div>
            
            <div class="modal-footer">
                <asp:Button ID="btnConfirmReject" runat="server" Text="Confirm Reject" 
                            OnClick="btnConfirmReject_Click" CssClass="btn btn-danger" />
                <asp:Button ID="btnCancelReject" runat="server" Text="Cancel" 
                            OnClick="btnCancelReject_Click" CssClass="btn" />
            </div>
            
            <asp:HiddenField ID="hdnRejectionData" runat="server" />
        </div>
    </asp:Panel>
    <asp:Panel ID="pnlViewModal" runat="server" Visible="false" CssClass="view-modal-overlay">
    <div class="view-modal-content">
        <div class="view-modal-header">
            <h3>📋 Verification Request Details</h3>
            <button type="button" class="close-btn" onclick="closeViewModal()">&times;</button>
        </div>
        
        <div class="view-modal-body">
            <!-- Request Information -->
            <div class="request-info">
                <h4>📊 Request Information</h4>
                <div class="info-row">
                    <span class="info-label">Photographer:</span>
                    <span class="info-value"><asp:Label ID="lblViewPhotographerName" runat="server"></asp:Label></span>
                </div>
                <div class="info-row">
                    <span class="info-label">Business Name:</span>
                    <span class="info-value"><asp:Label ID="lblViewBusinessName" runat="server"></asp:Label></span>
                </div>
                <div class="info-row">
                    <span class="info-label">Request Date:</span>
                    <span class="info-value"><asp:Label ID="lblViewRequestDate" runat="server"></asp:Label></span>
                </div>
                <div class="info-row">
                    <span class="info-label">Status:</span>
                    <span class="info-value"><asp:Label ID="lblViewStatus" runat="server" CssClass="status-badge"></asp:Label></span>
                </div>
                <div class="info-row" id="remarksRow" runat="server" visible="false">
                    <span class="info-label">Admin Remarks:</span>
                    <span class="info-value"><asp:Label ID="lblViewRemarks" runat="server"></asp:Label></span>
                </div>
            </div>

            <!-- Portfolio Section -->
            <div class="document-section">
                <h5>🎨 Portfolio</h5>
                <asp:Panel ID="pnlPortfolioSection" runat="server">
                    <asp:HyperLink ID="lnkViewPortfolio" runat="server" Target="_blank" CssClass="view-btn portfolio-btn">
                        🔗 View Portfolio Website
                    </asp:HyperLink>
                    <button type="button" class="view-btn portfolio-btn" onclick="previewPortfolio()">
                        👁️ Preview in Modal
                    </button>
                </asp:Panel>
                <asp:Panel ID="pnlNoPortfolio" runat="server" Visible="false">
                    <p style="color: #888; font-style: italic;">No portfolio URL provided</p>
                </asp:Panel>
            </div>

            <!-- Document Section -->
            <div class="document-section">
                <h5>📄 Verification Document</h5>
                <asp:Panel ID="pnlDocumentSection" runat="server">
                    <asp:HyperLink ID="lnkViewDocument" runat="server" Target="_blank" CssClass="view-btn">
                        📥 Download/View Document
                    </asp:HyperLink>
                    <button type="button" class="view-btn" onclick="previewDocument()">
                        👁️ Preview Document
                    </button>
                    
                    <!-- Document Preview Area -->
                    <div id="documentPreview" class="document-preview" style="display: none;">
                        <iframe id="documentFrame" src=""></iframe>
                    </div>
                </asp:Panel>
                <asp:Panel ID="pnlNoDocument" runat="server" Visible="false">
                    <p style="color: #888; font-style: italic;">No document uploaded</p>
                </asp:Panel>
            </div>

            <!-- Portfolio Preview Area -->
            <div id="portfolioPreview" class="document-preview" style="display: none;">
                <iframe id="portfolioFrame" src=""></iframe>
            </div>
        </div>
    </div>
</asp:Panel>

    <script>
        // Enhanced JavaScript for immediate results and better UX

        function verifyPhotographer(photographerID, requestID) {
            try {
                console.log('verifyPhotographer called:', photographerID, requestID);

                // Validate parameters
                if (!photographerID || !requestID || photographerID <= 0 || requestID <= 0) {
                    console.error('Invalid parameters:', photographerID, requestID);
                    showNotification('Invalid photographer or request ID', 'error');
                    return false;
                }

                // Immediate UI feedback - disable buttons and show loading state
                var actionContainer = document.getElementById('actionButtons_' + photographerID + '_' + requestID);
                if (actionContainer) {
                    actionContainer.innerHTML = '<span class="text-info">⏳ Processing...</span>';
                }

                // Disable all buttons for this photographer to prevent double-clicks
                var allButtons = document.querySelectorAll('[data-photographer-id="' + photographerID + '"][data-request-id="' + requestID + '"]');
                allButtons.forEach(function (btn) {
                    btn.disabled = true;
                    btn.style.opacity = '0.6';
                    btn.style.cursor = 'not-allowed';
                });

                if (confirm('Are you sure you want to verify this photographer?\n\nThis action will:\n• Grant them verified status\n• Send them a notification\n• Cannot be easily undone')) {
                    console.log('User confirmed verification');

                    // Set hidden field values
                    var hfPhotographerID = document.getElementById('<%= hfPhotographerID.ClientID %>');
                    var hfRequestID = document.getElementById('<%= hfRequestID.ClientID %>');
                    var btnHiddenVerify = document.getElementById('<%= btnHiddenVerify.ClientID %>');

                    if (!hfPhotographerID || !hfRequestID || !btnHiddenVerify) {
                        console.error('Required form elements not found');
                        showNotification('System error: Form elements not found. Please refresh the page.', 'error');
                        restoreButtons(photographerID, requestID);
                        return false;
                    }

                    hfPhotographerID.value = photographerID.toString();
                    hfRequestID.value = requestID.toString();

                    console.log('Values set - triggering postback');

                    // Show processing notification
                    showNotification('Processing verification request...', 'info', 10000);

                    btnHiddenVerify.click();
                    return true;
                } else {
                    console.log('User cancelled verification');
                    restoreButtons(photographerID, requestID);
                    return false;
                }

            } catch (error) {
                console.error('Error in verifyPhotographer:', error);
                showNotification('An error occurred. Please refresh the page and try again.', 'error');
                restoreButtons(photographerID, requestID);
                return false;
            }
        }

        function rejectPhotographer(photographerID, requestID) {
            try {
                console.log('rejectPhotographer called:', photographerID, requestID);

                // Validate parameters
                if (!photographerID || !requestID || photographerID <= 0 || requestID <= 0) {
                    console.error('Invalid parameters:', photographerID, requestID);
                    showNotification('Invalid photographer or request ID', 'error');
                    return false;
                }

                // Immediate UI feedback
                var actionContainer = document.getElementById('actionButtons_' + photographerID + '_' + requestID);
                if (actionContainer) {
                    actionContainer.innerHTML = '<span class="text-warning">⏳ Processing...</span>';
                }

                // Disable buttons
                var allButtons = document.querySelectorAll('[data-photographer-id="' + photographerID + '"][data-request-id="' + requestID + '"]');
                allButtons.forEach(function (btn) {
                    btn.disabled = true;
                    btn.style.opacity = '0.6';
                    btn.style.cursor = 'not-allowed';
                });

                var reason = prompt('Please enter the reason for rejection:\n\n(This will be sent to the photographer)');

                if (reason && reason.trim().length > 0) {
                    console.log('User provided rejection reason');

                    // Set hidden field values
                    var hfPhotographerID = document.getElementById('<%= hfPhotographerID.ClientID %>');
                    var hfRequestID = document.getElementById('<%= hfRequestID.ClientID %>');
                    var hfRejectionReason = document.getElementById('<%= hfRejectionReason.ClientID %>');
                    var btnHiddenReject = document.getElementById('<%= btnHiddenReject.ClientID %>');
                    
                    if (!hfPhotographerID || !hfRequestID || !hfRejectionReason || !btnHiddenReject) {
                        console.error('Required form elements not found');
                        showNotification('System error: Form elements not found. Please refresh the page.', 'error');
                        restoreButtons(photographerID, requestID);
                        return false;
                    }

                    hfPhotographerID.value = photographerID.toString();
                    hfRequestID.value = requestID.toString();
                    hfRejectionReason.value = reason.trim();
                    
                    console.log('Values set - triggering postback');
                    
                    // Show processing notification
                    showNotification('Processing rejection request...', 'info', 10000);
                    
                    btnHiddenReject.click();
                    return true;
                } else {
                    console.log('User cancelled rejection or provided empty reason');
                    if (reason !== null) { // User clicked OK but entered empty string
                        showNotification('Rejection reason is required.', 'error');
                    }
                    restoreButtons(photographerID, requestID);
                    return false;
                }
                
            } catch (error) {
                console.error('Error in rejectPhotographer:', error);
                showNotification('An error occurred. Please refresh the page and try again.', 'error');
                restoreButtons(photographerID, requestID);
                return false;
            }
        }

        // Helper function to restore buttons to original state
        function restoreButtons(photographerID, requestID) {
            try {
                var actionContainer = document.getElementById('actionButtons_' + photographerID + '_' + requestID);
                if (actionContainer) {
                    // Restore original buttons
                    actionContainer.innerHTML = `
                        <button type="button" class="btn btn-success btn-sm" 
                                data-photographer-id="${photographerID}" data-request-id="${requestID}"
                                onclick="verifyPhotographer(${photographerID}, ${requestID})"
                                onmouseover="this.style.transform='scale(1.05)'"
                                onmouseout="this.style.transform='scale(1)'">
                            ✓ Verify
                        </button>
                        <button type="button" class="btn btn-danger btn-sm" 
                                data-photographer-id="${photographerID}" data-request-id="${requestID}"
                                onclick="rejectPhotographer(${photographerID}, ${requestID})"
                                onmouseover="this.style.transform='scale(1.05)'"
                                onmouseout="this.style.transform='scale(1)'">
                            ✗ Reject
                        </button>
                    `;
                }
            } catch (error) {
                console.error('Error restoring buttons:', error);
            }
        }

        // Enhanced notification system
        function showNotification(message, type, duration) {
            try {
                type = type || 'info';
                duration = duration || 5000;
                
                // Remove existing notifications of the same type
                var existingNotifications = document.querySelectorAll('.custom-notification');
                existingNotifications.forEach(function(notification) {
                    notification.remove();
                });

                // Create notification element
                var notification = document.createElement('div');
                notification.className = 'custom-notification alert';
                
                // Set type-specific styling
                switch(type) {
                    case 'success':
                        notification.className += ' alert-success';
                        notification.style.borderLeft = '4px solid #27ae60';
                        notification.style.backgroundColor = '#d4edda';
                        notification.style.color = '#155724';
                        break;
                    case 'error':
                        notification.className += ' alert-danger';
                        notification.style.borderLeft = '4px solid #e74c3c';
                        notification.style.backgroundColor = '#f8d7da';
                        notification.style.color = '#721c24';
                        break;
                    case 'warning':
                        notification.className += ' alert-warning';
                        notification.style.borderLeft = '4px solid #f39c12';
                        notification.style.backgroundColor = '#fff3cd';
                        notification.style.color = '#856404';
                        break;
                    default:
                        notification.className += ' alert-info';
                        notification.style.borderLeft = '4px solid #3498db';
                        notification.style.backgroundColor = '#d1ecf1';
                        notification.style.color = '#0c5460';
                }

                // Style the notification
                notification.style.cssText += `
                    position: fixed;
                    top: 20px;
                    right: 20px;
                    z-index: 9999;
                    padding: 15px 20px;
                    border-radius: 6px;
                    box-shadow: 0 4px 12px rgba(0,0,0,0.15);
                    max-width: 400px;
                    font-family: -apple-system, BlinkMacSystemFont, 'Segoe UI', Roboto, sans-serif;
                    font-size: 14px;
                    line-height: 1.4;
                    animation: slideInFromRight 0.3s ease-out;
                    border: 1px solid transparent;
                `;

                // Set content
                var icon = '';
                switch(type) {
                    case 'success': icon = '✅'; break;
                    case 'error': icon = '❌'; break;
                    case 'warning': icon = '⚠️'; break;
                    default: icon = 'ℹ️';
                }
                
                notification.innerHTML = `
                    <div style="display: flex; align-items: flex-start;">
                        <span style="margin-right: 10px; font-size: 16px;">${icon}</span>
                        <div style="flex: 1;">
                            <div style="font-weight: 600; margin-bottom: 4px;">
                                ${type.charAt(0).toUpperCase() + type.slice(1)}
                            </div>
                            <div>${message}</div>
                        </div>
                        <button onclick="this.parentElement.parentElement.remove()" 
                                style="background: none; border: none; font-size: 18px; cursor: pointer; margin-left: 10px; opacity: 0.7; padding: 0; line-height: 1;"
                                onmouseover="this.style.opacity='1'" onmouseout="this.style.opacity='0.7'">
                            ×
                        </button>
                    </div>
                `;

                // Add animation styles if not already added
                if (!document.getElementById('notification-animations')) {
                    var style = document.createElement('style');
                    style.id = 'notification-animations';
                    style.textContent = `
                        @keyframes slideInFromRight {
                            from { transform: translateX(100%); opacity: 0; }
                            to { transform: translateX(0); opacity: 1; }
                        }
                        @keyframes slideOutToRight {
                            from { transform: translateX(0); opacity: 1; }
                            to { transform: translateX(100%); opacity: 0; }
                        }
                    `;
                    document.head.appendChild(style);
                }

                document.body.appendChild(notification);

                // Auto-remove with animation
                setTimeout(function() {
                    if (notification && notification.parentNode) {
                        notification.style.animation = 'slideOutToRight 0.3s ease-in forwards';
                        setTimeout(function() {
                            if (notification && notification.parentNode) {
                                notification.remove();
                            }
                        }, 300);
                    }
                }, duration);

            } catch (error) {
                console.error('Error showing notification:', error);
                // Fallback to alert
                alert(message);
            }
        }

        // Row highlighting function
        function highlightRow(element) {
            try {
                if (!element) {
                    console.warn('No element provided to highlightRow');
                    return;
                }

                console.log('Highlighting row');
                var originalBg = element.style.backgroundColor;
                element.style.backgroundColor = '#e8f4f8';
                element.style.transition = 'background-color 0.3s ease';
                
                setTimeout(function() {
                    try {
                        element.style.backgroundColor = originalBg;
                    } catch (e) {
                        console.error('Error removing highlight:', e);
                    }
                }, 2000);
                
            } catch (error) {
                console.error('Error in highlightRow:', error);
            }
        }

        // Page initialization with enhanced features
        function initializePage() {
            try {
                console.log('Initializing photographers page...');
                
                // Add loading state management
                if (typeof __doPostBack === 'function') {
                    var originalPostback = __doPostBack;
                    window.__doPostBack = function(eventTarget, eventArgument) {
                        // Show global loading if it's a verification action
                        if (eventTarget && (eventTarget.indexOf('btnHidden') !== -1)) {
                            showNotification('Processing request...', 'info', 10000);
                        }
                        return originalPostback(eventTarget, eventArgument);
                    };
                }

                // Auto-hide alerts after 5 seconds
                setTimeout(function() {
                    try {
                        var alerts = document.querySelectorAll('.alert-success, .alert-info');
                        console.log('Found', alerts.length, 'alerts to hide');
                        
                        for (var i = 0; i < alerts.length; i++) {
                            try {
                                alerts[i].style.opacity = '0';
                                alerts[i].style.transition = 'opacity 0.5s ease';
                            } catch (e) {
                                console.error('Error hiding alert', i, ':', e);
                            }
                        }
                    } catch (e) {
                        console.error('Error in alert hiding:', e);
                    }
                }, 5000);

                // Add Enter key support for search with better UX
                var searchInput = document.querySelector('input[type="text"][id*="txtSearch"]');
                if (searchInput) {
                    console.log('Adding Enter key support to search');
                    searchInput.addEventListener('keypress', function(e) {
                        try {
                            if (e.key === 'Enter' || e.keyCode === 13) {
                                e.preventDefault();
                                var searchButton = document.querySelector('input[type="submit"][id*="btnSearch"]');
                                if (searchButton) {
                                    showNotification('Searching...', 'info', 3000);
                                    searchButton.click();
                                }
                            }
                        } catch (error) {
                            console.error('Error in search keypress:', error);
                        }
                    });

                    // Add search input styling
                    searchInput.style.transition = 'border-color 0.3s ease';
                    searchInput.addEventListener('focus', function() {
                        this.style.borderColor = '#3498db';
                        this.style.boxShadow = '0 0 5px rgba(52, 152, 219, 0.3)';
                    });
                    searchInput.addEventListener('blur', function() {
                        this.style.borderColor = '#ddd';
                        this.style.boxShadow = 'none';
                    });
                }

                // Add hover effects to action buttons
                var actionButtons = document.querySelectorAll('.btn');
                actionButtons.forEach(function(btn) {
                    if (btn.onclick) {
                        btn.style.transition = 'all 0.3s ease';
                    }
                });

                // Validate required elements
                validateRequiredElements();
                
                console.log('Page initialization completed successfully');
                
            } catch (error) {
                console.error('Error during page initialization:', error);
                showNotification('Page initialization completed with some errors. Check console for details.', 'warning');
            }
        }

        // Validate required form elements
        function validateRequiredElements() {
            try {
                console.log('Validating required elements...');
                
                var requiredIds = [
                    '<%= hfPhotographerID.ClientID %>',
                    '<%= hfRequestID.ClientID %>',
                    '<%= hfRejectionReason.ClientID %>',
                    '<%= btnHiddenVerify.ClientID %>',
                    '<%= btnHiddenReject.ClientID %>'
                ];

                var missingElements = [];

                for (var i = 0; i < requiredIds.length; i++) {
                    var element = document.getElementById(requiredIds[i]);
                    if (!element) {
                        missingElements.push(requiredIds[i]);
                    }
                }

                if (missingElements.length > 0) {
                    console.warn('Missing required elements:', missingElements);
                    showNotification('Some form elements are missing. Functionality may be limited.', 'warning');
                    return false;
                } else {
                    console.log('All required elements found');
                    return true;
                }

            } catch (error) {
                console.error('Error validating elements:', error);
                return false;
            }
        }

        // Enhanced error handling
        function handlePageError(message, source, lineno, colno, error) {
            try {
                console.error('Page Error:', {
                    message: message,
                    source: source,
                    line: lineno,
                    column: colno,
                    error: error
                });

                // Only show notification for critical errors
                if (message && message.indexOf('Script error') === -1 && message.indexOf('ResizeObserver') === -1) {
                    showNotification('A JavaScript error occurred. Check console for details.', 'warning');
                }

            } catch (e) {
                // Even error handling can fail, so wrap it
                console.error('Error in error handler:', e);
            }

            return false; // Let default error handling continue
        }

        // Set up error handling
        window.onerror = handlePageError;

        // Modern browsers error handling
        window.addEventListener('error', function (e) {
            handlePageError(e.message, e.filename, e.lineno, e.colno, e.error);
        });

        // Unhandled promise rejection handling
        window.addEventListener('unhandledrejection', function (e) {
            console.error('Unhandled promise rejection:', e.reason);
            showNotification('An unexpected error occurred. Please refresh the page if issues persist.', 'warning');
        });

        // Initialize when DOM is ready
        if (document.readyState === 'loading') {
            document.addEventListener('DOMContentLoaded', initializePage);
        } else {
            // DOM is already loaded
            setTimeout(initializePage, 100);
        }

        // Fallback initialization for older browsers
        window.addEventListener('load', function () {
            if (typeof initializePage === 'function') {
                setTimeout(initializePage, 200); // Small delay to ensure everything is ready
            }
        });

        // Add page visibility change handling to refresh data when tab becomes visible
        document.addEventListener('visibilitychange', function () {
            if (!document.hidden) {
                console.log('Page became visible, checking for updates...');
                // Could add logic here to refresh data if needed
            }
        });

        console.log('Photographers page JavaScript loaded successfully');
    </script>

</asp:Content>