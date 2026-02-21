<%@ Page Title="Booking Requests" Language="C#" MasterPageFile="~/Photographer/PhotographerSite.Master" AutoEventWireup="true" CodeBehind="BookingRequests.aspx.cs" Inherits="LensLink_2.Photographer.BookingRequests" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <style>
        .booking-card {
            background: white;
            border-radius: 12px;
            box-shadow: 0 4px 16px rgba(0,0,0,0.1);
            border: 1px solid #e9ecef;
            transition: all 0.3s ease;
            margin-bottom: 20px;
        }

        .booking-card:hover {
            transform: translateY(-2px);
            box-shadow: 0 8px 24px rgba(0,0,0,0.15);
        }

        .booking-header {
            background: linear-gradient(135deg, #f8f9fa 0%, #e9ecef 100%);
            border-radius: 12px 12px 0 0;
            padding: 20px;
            border-bottom: 1px solid #dee2e6;
        }

        .booking-body {
            padding: 20px;
        }

        .booking-footer {
            background-color: #f8f9fa;
            border-radius: 0 0 12px 12px;
            padding: 15px 20px;
            border-top: 1px solid #dee2e6;
            display: flex;
            justify-content: space-between;
            align-items: center;
        }

        .status-badge {
            padding: 4px 12px;
            border-radius: 20px;
            font-size: 0.8rem;
            font-weight: 600;
            text-transform: uppercase;
        }

        .status-pending {
            background-color: #fff3cd;
            color: #856404;
            border: 1px solid #ffeaa7;
        }

        .status-accepted {
            background-color: #d1e7dd;
            color: #0f5132;
            border: 1px solid #badbcc;
        }

        .status-rejected {
            background-color: #f8d7da;
            color: #721c24;
            border: 1px solid #f5c2c7;
        }

        .status-cancelled {
            background-color: #e2e3e5;
            color: #41464b;
            border: 1px solid #c4c8cc;
        }

        .priority-high {
            border-left: 4px solid #dc3545;
        }

        .priority-urgent {
            border-left: 4px solid #fd7e14;
        }

        .priority-normal {
            border-left: 4px solid #6c757d;
        }

        .event-icon {
            width: 40px;
            height: 40px;
            border-radius: 50%;
            display: flex;
            align-items: center;
            justify-content: center;
            font-size: 1.2rem;
            margin-right: 15px;
        }

        .wedding-icon { background-color: #ffeaa7; color: #fdcb6e; }
        .portrait-icon { background-color: #fd79a8; color: #e84393; }
        .event-icon-default { background-color: #74b9ff; color: #0984e3; }

        .booking-details {
            display: grid;
            grid-template-columns: repeat(auto-fit, minmax(200px, 1fr));
            gap: 15px;
            margin-top: 15px;
        }

        .detail-item {
            display: flex;
            align-items: center;
            padding: 8px 0;
        }

        .detail-item i {
            width: 20px;
            margin-right: 10px;
            color: #6c757d;
        }

        .btn-action {
            margin: 0 5px;
            border-radius: 20px;
            padding: 5px 15px;
            font-size: 0.9rem;
            font-weight: 500;
        }

        .filters-section {
            background: white;
            border-radius: 12px;
            box-shadow: 0 2px 8px rgba(0,0,0,0.1);
            padding: 20px;
            margin-bottom: 25px;
        }

        .no-bookings {
            text-align: center;
            padding: 60px 20px;
            color: #6c757d;
        }

        .no-bookings i {
            font-size: 4rem;
            margin-bottom: 20px;
            opacity: 0.5;
        }

        .booking-summary-stats {
            display: grid;
            grid-template-columns: repeat(auto-fit, minmax(200px, 1fr));
            gap: 20px;
            margin-bottom: 25px;
        }

        .stat-card {
            background: white;
            border-radius: 12px;
            box-shadow: 0 2px 8px rgba(0,0,0,0.1);
            padding: 20px;
            text-align: center;
            border: 1px solid #e9ecef;
        }

        .stat-number {
            font-size: 2.5rem;
            font-weight: bold;
            color: #2c3e50;
            margin-bottom: 5px;
        }

        .stat-label {
            color: #6c757d;
            font-weight: 500;
            text-transform: uppercase;
            font-size: 0.85rem;
        }

        .quote-section {
            background-color: #f8f9fa;
            border-radius: 8px;
            padding: 15px;
            margin-top: 15px;
            border: 1px solid #dee2e6;
        }

        .quote-input {
            display: flex;
            gap: 10px;
            align-items: end;
        }

        .modal-content {
            border-radius: 12px;
            box-shadow: 0 10px 40px rgba(0,0,0,0.2);
        }

        .modal-header {
            background: linear-gradient(135deg, #2c3e50 0%, #34495e 100%);
            color: white;
            border-radius: 12px 12px 0 0;
        }

        .pagination-container {
            display: flex;
            justify-content: center;
            margin-top: 30px;
        }

        .alert-custom {
            border-radius: 8px;
            border: none;
            padding: 15px 20px;
            margin-bottom: 20px;
        }

        @media (max-width: 768px) {
            .booking-details {
                grid-template-columns: 1fr;
            }
            
            .booking-footer {
                flex-direction: column;
                gap: 10px;
            }
            
            .btn-action {
                width: 100%;
                margin: 2px 0;
            }
        }
    </style>
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <div class="row">
        <div class="col-12">
            <div class="d-flex justify-content-between align-items-center mb-4">
                <div>
                    <h2 class="mb-1">
                        <i class="fas fa-calendar-check text-primary"></i>
                        Booking Requests
                    </h2>
                    <p class="text-muted mb-0">Manage your incoming photography requests</p>
                </div>
                <div>
                    <asp:Button ID="btnRefresh" runat="server" CssClass="btn btn-outline-primary" 
                        Text="🔄 Refresh" OnClick="btnRefresh_Click" />
                </div>
            </div>

            <!-- Statistics Cards -->
            <div class="booking-summary-stats">
                <div class="stat-card">
                    <div class="stat-number text-warning">
                        <asp:Label ID="lblPendingCount" runat="server" Text="0"></asp:Label>
                    </div>
                    <div class="stat-label">Pending Requests</div>
                </div>
                <div class="stat-card">
                    <div class="stat-number text-success">
                        <asp:Label ID="lblAcceptedCount" runat="server" Text="0"></asp:Label>
                    </div>
                    <div class="stat-label">Accepted Today</div>
                </div>
                <div class="stat-card">
                    <div class="stat-number text-info">
                        <asp:Label ID="lblTotalRevenue" runat="server" Text="$0"></asp:Label>
                    </div>
                    <div class="stat-label">Potential Revenue</div>
                </div>
                <div class="stat-card">
                    <div class="stat-number text-primary">
                        <asp:Label ID="lblThisWeekCount" runat="server" Text="0"></asp:Label>
                    </div>
                    <div class="stat-label">This Week</div>
                </div>
            </div>

            <!-- Filters Section -->
            <div class="filters-section">
                <div class="row align-items-end">
                    <div class="col-md-3">
                        <label class="form-label">Status Filter:</label>
                        <asp:DropDownList ID="ddlStatusFilter" runat="server" CssClass="form-select" AutoPostBack="true" OnSelectedIndexChanged="ddlStatusFilter_SelectedIndexChanged">
                            <asp:ListItem Value="" Text="All Statuses" />
                            <asp:ListItem Value="Pending" Text="Pending" />
                            <asp:ListItem Value="Accepted" Text="Accepted" />
                            <asp:ListItem Value="Rejected" Text="Rejected" />
                            <asp:ListItem Value="Cancelled" Text="Cancelled" />
                        </asp:DropDownList>
                    </div>
                    <div class="col-md-3">
                        <label class="form-label">Event Type:</label>
                        <asp:DropDownList ID="ddlEventTypeFilter" runat="server" CssClass="form-select" AutoPostBack="true" OnSelectedIndexChanged="ddlEventTypeFilter_SelectedIndexChanged">
                            <asp:ListItem Value="" Text="All Events" />
                        </asp:DropDownList>
                    </div>
                    <div class="col-md-2">
                        <label class="form-label">Date From:</label>
                        <asp:TextBox ID="txtDateFrom" runat="server" CssClass="form-control" TextMode="Date" AutoPostBack="true" OnTextChanged="FilterChanged"></asp:TextBox>
                    </div>
                    <div class="col-md-2">
                        <label class="form-label">Date To:</label>
                        <asp:TextBox ID="txtDateTo" runat="server" CssClass="form-control" TextMode="Date" AutoPostBack="true" OnTextChanged="FilterChanged"></asp:TextBox>
                    </div>
                    <div class="col-md-2">
                        <asp:Button ID="btnClearFilters" runat="server" CssClass="btn btn-outline-secondary w-100" 
                            Text="Clear Filters" OnClick="btnClearFilters_Click" />
                    </div>
                </div>
            </div>

            <!-- Alert Messages -->
            <asp:Panel ID="pnlAlert" runat="server" Visible="false" CssClass="alert-custom">
                <asp:Label ID="lblAlert" runat="server"></asp:Label>
            </asp:Panel>

            <!-- Booking Requests List -->
            <asp:ListView ID="lvBookingRequests" runat="server" OnItemCommand="lvBookingRequests_ItemCommand" OnItemDataBound="lvBookingRequests_ItemDataBound">
                <LayoutTemplate>
                    <div id="itemPlaceholder" runat="server"></div>
                </LayoutTemplate>
                <ItemTemplate>
                    <div class="booking-card priority-normal" id="bookingCard" runat="server">
                        <div class="booking-header">
                            <div class="d-flex align-items-center justify-content-between">
                                <div class="d-flex align-items-center">
                                    <div class="event-icon event-icon-default" id="eventIcon" runat="server">
                                        <i class="fas fa-camera"></i>
                                    </div>
                                    <div>
                                        <h5 class="mb-1">
                                            <%# Eval("EventType") ?? "Photography Session" %>
                                            <span class="status-badge status-pending" id="statusBadge" runat="server">
                                                <%# Eval("Status") %>
                                            </span>
                                        </h5>
                                        <p class="mb-0 text-muted">
                                            <strong>Booking #<%# Eval("BookingID") %></strong> • 
                                            Requested <%# Convert.ToDateTime(Eval("BookingDate")).ToString("MMM dd, yyyy") %>
                                        </p>
                                    </div>
                                </div>
                                <div class="text-end">
                                    <div class="h5 mb-0 text-success">
                                        <%# Eval("ClientBudget") != DBNull.Value ? 
                                            "$" + Convert.ToDecimal(Eval("ClientBudget")).ToString("N0") : 
                                            "Budget not specified" %>
                                    </div>
                                    <small class="text-muted">Client Budget</small>
                                </div>
                            </div>
                        </div>

                        <div class="booking-body">
                            <div class="row">
                                <div class="col-md-8">
                                    <div class="booking-details">
                                        <div class="detail-item">
                                            <i class="fas fa-user"></i>
                                            <span><strong>Client:</strong> <%# GetClientName(Eval("ClientID")) %></span>
                                        </div>
                                        <div class="detail-item">
                                            <i class="fas fa-calendar-alt"></i>
                                            <span><strong>Date:</strong> <%# Convert.ToDateTime(Eval("EventDate")).ToString("dddd, MMMM dd, yyyy") %></span>
                                        </div>
                                        <div class="detail-item">
                                            <i class="fas fa-clock"></i>
                                            <span><strong>Time:</strong> 
                                                <%# Eval("StartTime") != DBNull.Value ? 
                                                    TimeSpan.Parse(Eval("StartTime").ToString()).ToString(@"hh\:mm") + " - " + 
                                                    (Eval("EndTime") != DBNull.Value ? TimeSpan.Parse(Eval("EndTime").ToString()).ToString(@"hh\:mm") : "TBD") :
                                                    "Time TBD" %>
                                            </span>
                                        </div>
                                        <div class="detail-item">
                                            <i class="fas fa-hourglass-half"></i>
                                            <span><strong>Duration:</strong> 
                                                <%# Eval("Duration") != DBNull.Value ? Eval("Duration") + " hours" : "TBD" %>
                                            </span>
                                        </div>
                                        <div class="detail-item">
                                            <i class="fas fa-map-marker-alt"></i>
                                            <span><strong>Location:</strong> <%# Eval("Location") ?? "TBD" %></span>
                                        </div>
                                        <div class="detail-item">
                                            <i class="fas fa-tag"></i>
                                            <span><strong>Category:</strong> <%# GetCategoryName(Eval("CategoryID")) %></span>
                                        </div>
                                    </div>

                                    <%# !string.IsNullOrEmpty(Eval("Description")?.ToString()) ? 
                                        "<div class='mt-3'><strong>Description:</strong><br/><div class='text-muted'>" + Eval("Description") + "</div></div>" : "" %>

                                    <%# !string.IsNullOrEmpty(Eval("SpecialRequests")?.ToString()) ? 
                                        "<div class='mt-2'><strong>Special Requests:</strong><br/><div class='text-muted'>" + Eval("SpecialRequests") + "</div></div>" : "" %>
                                </div>

                                <div class="col-md-4">
                                    <div class="quote-section" id="quoteSection" runat="server" visible='<%# Eval("Status").ToString() == "Pending" %>'>
                                        <h6 class="mb-3">Provide Quote</h6>
                                        <div class="quote-input">
                                            <div class="flex-grow-1">
                                                <label class="form-label">Your Price ($)</label>
                                                <asp:TextBox ID="txtQuotePrice" runat="server" CssClass="form-control" 
                                                    placeholder="Enter your quote" TextMode="Number" step="0.01" min="0"></asp:TextBox>
                                            </div>
                                        </div>
                                        <div class="mt-2">
                                            <label class="form-label">Quote Notes (Optional)</label>
                                            <asp:TextBox ID="txtQuoteNotes" runat="server" CssClass="form-control" 
                                                TextMode="MultiLine" Rows="2" placeholder="Additional details..."></asp:TextBox>
                                        </div>
                                    </div>

                                    <%# Eval("QuotedPrice") != DBNull.Value ? 
                                        "<div class='quote-section'><h6 class='text-success'>Your Quote: $" + 
                                        Convert.ToDecimal(Eval("QuotedPrice")).ToString("N2") + "</h6></div>" : "" %>
                                </div>
                            </div>
                        </div>

                        <div class="booking-footer">
                            <div class="text-muted">
                                <small>
                                    <i class="fas fa-info-circle"></i>
                                    <%# GetTimeAgo(Convert.ToDateTime(Eval("BookingDate"))) %>
                                </small>
                            </div>
                            <div class="action-buttons">
                                <asp:Button ID="btnAccept" runat="server" CssClass="btn btn-success btn-action" 
                                    Text="✓ Accept" CommandName="Accept" CommandArgument='<%# Eval("BookingID") %>'
                                    Visible='<%# Eval("Status").ToString() == "Pending" %>' />
                                
                                <asp:Button ID="btnReject" runat="server" CssClass="btn btn-danger btn-action" 
                                    Text="✗ Reject" CommandName="Reject" CommandArgument='<%# Eval("BookingID") %>'
                                    Visible='<%# Eval("Status").ToString() == "Pending" %>' />
                                
                                <asp:Button ID="btnViewDetails" runat="server" CssClass="btn btn-outline-primary btn-action" 
                                    Text="📋 Details" CommandName="ViewDetails" CommandArgument='<%# Eval("BookingID") %>' />
                                
                                <asp:Button ID="btnContact" runat="server" CssClass="btn btn-outline-info btn-action" 
                                    Text="💬 Contact" CommandName="Contact" CommandArgument='<%# Eval("ClientID") %>' />
                            </div>
                        </div>
                    </div>
                </ItemTemplate>
                <EmptyDataTemplate>
                    <!-- This will be handled by pnlNoBookings -->
                </EmptyDataTemplate>
            </asp:ListView>

            <!-- No Bookings Message -->
            <asp:Panel ID="pnlNoBookings" runat="server" Visible="false" CssClass="no-bookings">
                <i class="fas fa-calendar-times"></i>
                <h4>No Booking Requests</h4>
                <p>You don't have any booking requests at the moment. When clients request your services, they'll appear here.</p>
                <asp:Button ID="btnCheckAgain" runat="server" CssClass="btn btn-primary" 
                    Text="🔄 Check Again" OnClick="btnRefresh_Click" />
            </asp:Panel>

            <!-- Pagination -->
            <div class="pagination-container">
                <asp:DataPager ID="dpBookings" runat="server" PagedControlID="lvBookingRequests" PageSize="10">
                    <Fields>
                        <asp:NextPreviousPagerField ButtonType="Button" ShowFirstPageButton="true" ShowLastPageButton="true"
                            FirstPageText="First" LastPageText="Last" NextPageText="Next" PreviousPageText="Previous"
                            ButtonCssClass="btn btn-outline-primary btn-sm me-1" />
                    </Fields>
                </asp:DataPager>
            </div>
        </div>
    </div>

    <!-- Booking Details Modal -->
    <div class="modal fade" id="modalBookingDetails" tabindex="-1" aria-labelledby="modalBookingDetailsLabel" aria-hidden="true">
        <div class="modal-dialog modal-lg">
            <div class="modal-content">
                <div class="modal-header">
                    <h5 class="modal-title" id="modalBookingDetailsLabel">
                        <i class="fas fa-info-circle"></i>
                        Booking Details
                    </h5>
                    <button type="button" class="btn-close btn-close-white" data-bs-dismiss="modal" aria-label="Close"></button>
                </div>
                <div class="modal-body">
                    <asp:Panel ID="pnlModalContent" runat="server">
                        <!-- Modal content will be populated dynamically -->
                    </asp:Panel>
                </div>
                <div class="modal-footer">
                    <button type="button" class="btn btn-secondary" data-bs-dismiss="modal">Close</button>
                </div>
            </div>
        </div>
    </div>

    <!-- Rejection Reason Modal -->
    <div class="modal fade" id="modalRejectReason" tabindex="-1" aria-labelledby="modalRejectReasonLabel" aria-hidden="true">
        <div class="modal-dialog">
            <div class="modal-content">
                <div class="modal-header">
                    <h5 class="modal-title" id="modalRejectReasonLabel">
                        <i class="fas fa-times-circle"></i>
                        Reject Booking Request
                    </h5>
                    <button type="button" class="btn-close btn-close-white" data-bs-dismiss="modal" aria-label="Close"></button>
                </div>
                <div class="modal-body">
                    <div class="mb-3">
                        <label for="txtRejectionReason" class="form-label">Reason for rejection (optional):</label>
                        <asp:TextBox ID="txtRejectionReason" runat="server" CssClass="form-control" 
                            TextMode="MultiLine" Rows="4" placeholder="Please provide a reason for rejecting this booking..."></asp:TextBox>
                    </div>
                    <asp:HiddenField ID="hfRejectBookingID" runat="server" />
                </div>
                <div class="modal-footer">
                    <button type="button" class="btn btn-secondary" data-bs-dismiss="modal">Cancel</button>
                    <asp:Button ID="btnConfirmReject" runat="server" CssClass="btn btn-danger" 
                        Text="✗ Reject Booking" OnClick="btnConfirmReject_Click" />
                </div>
            </div>
        </div>
    </div>
    <script src="https://cdn.jsdelivr.net/npm/bootstrap@5.3.0/dist/js/bootstrap.bundle.min.js"></script>
    <script>
        function showRejectModal(bookingId) {
            document.getElementById('<%= hfRejectBookingID.ClientID %>').value = bookingId;
            var modal = new bootstrap.Modal(document.getElementById('modalRejectReason'));
            modal.show();
        }

        function showSuccessMessage(message) {
            // Show success alert
            var alertPanel = document.getElementById('<%= pnlAlert.ClientID %>');
            var alertLabel = document.getElementById('<%= lblAlert.ClientID %>');
            
            alertPanel.className = 'alert-custom alert alert-success';
            alertLabel.textContent = message;
            alertPanel.style.display = 'block';
            
            // Auto hide after 5 seconds
            setTimeout(function() {
                alertPanel.style.display = 'none';
            }, 5000);
        }

        function showErrorMessage(message) {
            var alertPanel = document.getElementById('<%= pnlAlert.ClientID %>');
            var alertLabel = document.getElementById('<%= lblAlert.ClientID %>');
            
            alertPanel.className = 'alert-custom alert alert-danger';
            alertLabel.textContent = message;
            alertPanel.style.display = 'block';
            
            setTimeout(function() {
                alertPanel.style.display = 'none';
            }, 5000);
        }

        // Auto-refresh every 5 minutes for new bookings
        setInterval(function() {
            <%= Page.ClientScript.GetPostBackEventReference(btnRefresh, "") %>;
        }, 300000); // 5 minutes
    </script>
</asp:Content>