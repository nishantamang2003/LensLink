<%@ Page Title="Manage Bookings" Language="C#" MasterPageFile="~/Admin/AdminSite.Master" AutoEventWireup="true" CodeBehind="Bookings.aspx.cs" Inherits="LensLink_2.Admin.Bookings" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <style>
        :root {
            --primary-color: #6c5ce7;
            --secondary-color: #a29bfe;
            --success-color: #00b894;
            --warning-color: #fdcb6e;
            --danger-color: #d63031;
            --info-color: #0984e3;
            --light-color: #f5f6fa;
            --dark-color: #2d3436;
        }
        
        .booking-dashboard {
            background: linear-gradient(135deg, var(--primary-color) 0%, var(--secondary-color) 100%);
            color: white;
            padding: 25px;
            border-radius: 10px;
            margin-bottom: 25px;
            box-shadow: 0 4px 20px rgba(108, 92, 231, 0.3);
        }
        
        .stats-card {
            background: white;
            padding: 20px;
            border-radius: 10px;
            box-shadow: 0 4px 15px rgba(0,0,0,0.05);
            text-align: center;
            margin-bottom: 20px;
            transition: transform 0.3s ease;
            border-left: 4px solid transparent;
        }
        
        .stats-card:hover {
            transform: translateY(-5px);
        }
        
        .stats-card.total { border-left-color: var(--primary-color); }
        .stats-card.pending { border-left-color: var(--warning-color); }
        .stats-card.confirmed { border-left-color: var(--success-color); }
        .stats-card.today { border-left-color: var(--info-color); }
        
        .stats-number {
            font-size: 2.5rem;
            font-weight: 700;
            margin-bottom: 5px;
        }
        
        .stats-label {
            font-size: 0.9rem;
            color: #666;
            text-transform: uppercase;
            letter-spacing: 1px;
        }
        
        .filter-panel {
            background: white;
            padding: 20px;
            border-radius: 10px;
            margin-bottom: 25px;
            box-shadow: 0 4px 15px rgba(0,0,0,0.05);
        }
        
        .booking-grid-container {
            background: white;
            border-radius: 10px;
            overflow: hidden;
            box-shadow: 0 4px 15px rgba(0,0,0,0.05);
            margin-bottom: 30px;
        }
        
        .grid-header {
            background: var(--dark-color) !important;
            color: white !important;
            font-weight: 600 !important;
            text-transform: uppercase;
            font-size: 0.8rem;
            letter-spacing: 0.5px;
        }
        
        .status-badge {
            padding: 5px 12px;
            border-radius: 20px;
            font-size: 0.75rem;
            font-weight: 600;
            text-transform: uppercase;
            letter-spacing: 0.5px;
            display: inline-block;
        }
        
        .status-pending { 
            background-color: rgba(253, 203, 110, 0.2);
            color: #e17055;
        }
        .status-confirmed { 
            background-color: rgba(0, 184, 148, 0.2);
            color: var(--success-color);
        }
        .status-cancelled { 
            background-color: rgba(214, 48, 49, 0.2);
            color: var(--danger-color);
        }
        .status-completed { 
            background-color: rgba(9, 132, 227, 0.2);
            color: var(--info-color);
        }
        
        .payment-status {
            font-size: 0.75rem;
            font-weight: 600;
            padding: 5px 10px;
            border-radius: 20px;
            display: inline-block;
        }
        
        .payment-pending { 
            background-color: rgba(253, 203, 110, 0.2);
            color: #e17055;
        }
        .payment-paid { 
            background-color: rgba(0, 184, 148, 0.2);
            color: var(--success-color);
        }
        .payment-refunded { 
            background-color: rgba(9, 132, 227, 0.2);
            color: var(--info-color);
        }
        .payment-failed { 
            background-color: rgba(214, 48, 49, 0.2);
            color: var(--danger-color);
        }
        
        .action-btn {
            padding: 5px 10px;
            border-radius: 4px;
            font-size: 0.75rem;
            font-weight: 600;
            margin-right: 5px;
            transition: all 0.2s ease;
            border: none;
        }
        
        .action-btn:hover {
            transform: translateY(-2px);
            box-shadow: 0 2px 5px rgba(0,0,0,0.1);
        }
        
        .btn-edit {
            background-color: var(--warning-color);
            color: #fff;
        }
        
        .btn-delete {
            background-color: var(--danger-color);
            color: #fff;
        }
        
        .update-panel {
            background: white;
            padding: 25px;
            border-radius: 10px;
            box-shadow: 0 4px 15px rgba(0,0,0,0.05);
            margin-bottom: 25px;
            border-top: 4px solid var(--primary-color);
        }
        
        .table th {
            padding: 15px 10px !important;
            vertical-align: middle !important;
        }
        
        .table td {
            padding: 15px 10px !important;
            vertical-align: middle !important;
            border-bottom: 1px solid #f1f2f6 !important;
        }
        
        .table-hover tbody tr:hover {
            background-color: #f8f9fa;
        }
        
        .event-details {
            line-height: 1.4;
        }
        
        .event-details strong {
            display: block;
            color: var(--dark-color);
        }
        
        .event-details small {
            color: #666;
            font-size: 0.8rem;
        }
        
        .price-badge {
            font-weight: 700;
            font-size: 0.9rem;
            padding: 5px 10px;
            border-radius: 4px;
            background-color: rgba(0, 184, 148, 0.1);
            color: var(--success-color);
            display: inline-block;
        }
        
        .upcoming-event {
            background-color: rgba(9, 132, 227, 0.05) !important;
            border-left: 4px solid var(--info-color);
        }
        
        .past-due-event {
            background-color: rgba(214, 48, 49, 0.05) !important;
            border-left: 4px solid var(--danger-color);
        }
        
        .empty-grid-message {
            padding: 50px 20px;
            text-align: center;
            color: #666;
        }
        
        .empty-grid-icon {
            font-size: 3rem;
            color: #dfe6e9;
            margin-bottom: 15px;
        }
        
        .form-control, .form-select {
            border-radius: 6px;
            padding: 8px 12px;
            border: 1px solid #ddd;
        }
        
        .btn {
            border-radius: 6px;
            padding: 8px 16px;
            font-weight: 600;
            transition: all 0.2s ease;
        }
        
        .btn-primary {
            background-color: var(--primary-color);
            border-color: var(--primary-color);
        }
        
        .btn-primary:hover {
            background-color: #5a4bc9;
            border-color: #5a4bc9;
            transform: translateY(-2px);
            box-shadow: 0 2px 10px rgba(108, 92, 231, 0.3);
        }
        
        .pagination {
            justify-content: center;
            padding: 20px 0;
        }
        
        .page-item.active .page-link {
            background-color: var(--primary-color);
            border-color: var(--primary-color);
        }
        
        .page-link {
            color: var(--primary-color);
        }
        
        .loading-overlay {
            position: fixed;
            top: 0;
            left: 0;
            width: 100%;
            height: 100%;
            background-color: rgba(255, 255, 255, 0.8);
            display: flex;
            justify-content: center;
            align-items: center;
            z-index: 9999;
            display: none;
        }
        
        .spinner {
            width: 40px;
            height: 40px;
            border: 4px solid #f3f3f3;
            border-top: 4px solid var(--primary-color);
            border-radius: 50%;
            animation: spin 1s linear infinite;
        }
        
        @keyframes spin {
            0% { transform: rotate(0deg); }
            100% { transform: rotate(360deg); }
        }
        
        @media (max-width: 768px) {
            .stats-card {
                margin-bottom: 15px;
            }
            
            .table-responsive {
                overflow-x: auto;
            }
            
            .filter-panel .row.g-3 > div {
                margin-bottom: 15px;
            }
            
            .action-buttons {
                display: flex;
                flex-direction: column;
                gap: 5px;
            }
            
            .action-btn {
                margin-right: 0;
                width: 100%;
            }
        }
    </style>
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <div class="loading-overlay" id="loadingOverlay">
        <div class="spinner"></div>
    </div>

    <div class="booking-dashboard">
        <div class="row align-items-center">
            <div class="col-md-8">
                <h2><i class="fas fa-calendar-check me-2"></i> Booking Management</h2>
                <p class="mb-0">View and manage all photography bookings and appointments</p>
            </div>
            <div class="col-md-4 text-md-end">
                <asp:Button ID="btnExport" runat="server" Text="Export to CSV" CssClass="btn btn-light" OnClick="btnExport_Click" OnClientClick="showLoading()" />
            </div>
        </div>
    </div>

    <!-- Statistics Dashboard -->
    <div class="row">
        <div class="col-md-3">
            <div class="stats-card total">
                <div class="stats-number text-primary">
                    <asp:Label ID="lblTotalBookings" runat="server" Text="0"></asp:Label>
                </div>
                <div class="stats-label">Total Bookings</div>
            </div>
        </div>
        <div class="col-md-3">
            <div class="stats-card pending">
                <div class="stats-number text-warning">
                    <asp:Label ID="lblPendingBookings" runat="server" Text="0"></asp:Label>
                </div>
                <div class="stats-label">Pending Approval</div>
            </div>
        </div>
        <div class="col-md-3">
            <div class="stats-card confirmed">
                <div class="stats-number text-success">
                    <asp:Label ID="lblConfirmedBookings" runat="server" Text="0"></asp:Label>
                </div>
                <div class="stats-label">Confirmed</div>
            </div>
        </div>
        <div class="col-md-3">
            <div class="stats-card today">
                <div class="stats-number text-info">
                    <asp:Label ID="lblTodayBookings" runat="server" Text="0"></asp:Label>
                </div>
                <div class="stats-label">Today's Bookings</div>
            </div>
        </div>
    </div>

    <!-- Status Update Panel -->
    <asp:Panel ID="pnlStatusUpdate" runat="server" Visible="false" CssClass="update-panel">
        <h4><i class="fas fa-edit me-2"></i> Update Booking Status</h4>
        <hr />
        <div class="row mb-3">
            <div class="col-md-4">
                <div class="mb-2">
                    <label class="form-label"><strong>Booking ID</strong></label>
                    <asp:Label ID="lblEditBookingID" runat="server" CssClass="form-control-plaintext fw-bold"></asp:Label>
                </div>
                <div class="mb-2">
                    <label class="form-label"><strong>Customer</strong></label>
                    <asp:Label ID="lblEditCustomer" runat="server" CssClass="form-control-plaintext"></asp:Label>
                </div>
            </div>
            <div class="col-md-4">
                <div class="mb-2">
                    <label class="form-label"><strong>Photographer</strong></label>
                    <asp:Label ID="lblEditPhotographer" runat="server" CssClass="form-control-plaintext"></asp:Label>
                </div>
                <div class="mb-2">
                    <label class="form-label"><strong>Event Type</strong></label>
                    <asp:Label ID="lblEditEventType" runat="server" CssClass="form-control-plaintext"></asp:Label>
                </div>
            </div>
            <div class="col-md-4">
                <div class="mb-2">
                    <label class="form-label"><strong>Event Date & Time</strong></label>
                    <asp:Label ID="lblEditEventDate" runat="server" CssClass="form-control-plaintext"></asp:Label>
                </div>
                <div class="mb-2">
                    <label class="form-label"><strong>Current Status</strong></label>
                    <asp:Label ID="lblCurrentStatus" runat="server" CssClass="form-control-plaintext"></asp:Label>
                </div>
            </div>
        </div>
        <div class="row">
            <div class="col-md-4">
                <label class="form-label"><strong>New Status</strong></label>
                <asp:DropDownList ID="ddlNewStatus" runat="server" CssClass="form-select">
                    <asp:ListItem Value="Pending" Text="Pending"></asp:ListItem>
                    <asp:ListItem Value="Confirmed" Text="Confirmed"></asp:ListItem>
                    <asp:ListItem Value="Cancelled" Text="Cancelled"></asp:ListItem>
                    <asp:ListItem Value="Completed" Text="Completed"></asp:ListItem>
                </asp:DropDownList>
            </div>
            <div class="col-md-8">
                <label class="form-label"><strong>Status Notes</strong></label>
                <asp:TextBox ID="txtStatusNotes" runat="server" CssClass="form-control" TextMode="MultiLine" Rows="3" placeholder="Add any notes about this status change..."></asp:TextBox>
            </div>
        </div>
        <div class="mt-4">
            <asp:Button ID="btnUpdateStatus" runat="server" Text="Update Status" CssClass="btn btn-primary me-2" OnClick="btnUpdateStatus_Click" OnClientClick="showLoading()" />
            <asp:Button ID="btnCancelUpdate" runat="server" Text="Cancel" CssClass="btn btn-outline-secondary" OnClick="btnCancelUpdate_Click" />
            <asp:HiddenField ID="hfSelectedBookingID" runat="server" />
        </div>
    </asp:Panel>

    <!-- Filter Panel -->
    <div class="filter-panel">
        <div class="row g-3">
            <div class="col-md-2">
                <label class="form-label"><strong>Status</strong></label>
                <asp:DropDownList ID="ddlStatusFilter" runat="server" CssClass="form-select" AutoPostBack="true" OnSelectedIndexChanged="ddlStatusFilter_SelectedIndexChanged">
                    <asp:ListItem Value="" Text="All Statuses"></asp:ListItem>
                    <asp:ListItem Value="Pending" Text="Pending"></asp:ListItem>
                    <asp:ListItem Value="Confirmed" Text="Confirmed"></asp:ListItem>
                    <asp:ListItem Value="Cancelled" Text="Cancelled"></asp:ListItem>
                    <asp:ListItem Value="Completed" Text="Completed"></asp:ListItem>
                </asp:DropDownList>
            </div>
            <div class="col-md-2">
                <label class="form-label"><strong>From Date</strong></label>
                <asp:TextBox ID="txtDateFrom" runat="server" CssClass="form-control" TextMode="Date"></asp:TextBox>
            </div>
            <div class="col-md-2">
                <label class="form-label"><strong>To Date</strong></label>
                <asp:TextBox ID="txtDateTo" runat="server" CssClass="form-control" TextMode="Date"></asp:TextBox>
            </div>
            <div class="col-md-3">
                <label class="form-label"><strong>Search</strong></label>
                <asp:TextBox ID="txtSearch" runat="server" CssClass="form-control" placeholder="Search by event type, location..."></asp:TextBox>
            </div>
            <div class="col-md-3 d-flex align-items-end">
                <div>
                    <asp:Button ID="btnFilter" runat="server" Text="Apply Filters" CssClass="btn btn-primary me-2" OnClick="btnFilter_Click" OnClientClick="showLoading()" />
                    <asp:Button ID="btnReset" runat="server" Text="Reset" CssClass="btn btn-outline-secondary" OnClick="btnReset_Click" OnClientClick="showLoading()" />
                </div>
            </div>
        </div>
    </div>

    <!-- Bookings Grid -->
    <div class="booking-grid-container">
        <div class="table-responsive">
            <asp:GridView ID="gvBookings" runat="server" 
                CssClass="table table-hover mb-0"
                AutoGenerateColumns="false"
                AllowPaging="true"
                PageSize="15"
                AllowSorting="true"
                OnPageIndexChanging="gvBookings_PageIndexChanging"
                OnSorting="gvBookings_Sorting"
                OnRowCommand="gvBookings_RowCommand"
                OnRowDataBound="gvBookings_RowDataBound"
                DataKeyNames="BookingID">
                
                <HeaderStyle CssClass="grid-header" />
                <PagerStyle CssClass="pagination" HorizontalAlign="Center" />
                <PagerSettings Mode="NumericFirstLast" PageButtonCount="5" />
                
                <Columns>
                    <asp:BoundField DataField="BookingID" HeaderText="ID" SortExpression="BookingID" ItemStyle-Width="70px" ItemStyle-CssClass="fw-bold" />
                    
                    <asp:TemplateField HeaderText="Client" SortExpression="ClientName">
                        <ItemTemplate>
                            <div class="event-details">
                                <strong><%# Eval("ClientName") %></strong>
                                <small>Booked on <%# FormatDate(Eval("BookingDate")) %></small>
                            </div>
                        </ItemTemplate>
                    </asp:TemplateField>
                    
                    <asp:TemplateField HeaderText="Photographer" SortExpression="PhotographerName">
                        <ItemTemplate>
                            <div class="event-details">
                                <strong><%# Eval("PhotographerName") %></strong>
                                <small><%# Eval("CategoryName") %></small>
                            </div>
                        </ItemTemplate>
                    </asp:TemplateField>
                    
                    <asp:TemplateField HeaderText="Event Details" SortExpression="EventType">
                        <ItemTemplate>
                            <div class="event-details">
                                <strong><%# Eval("EventType") %></strong>
                                <small><%# Eval("Location") %></small>
                            </div>
                        </ItemTemplate>
                    </asp:TemplateField>
                    
                    <asp:TemplateField HeaderText="Date & Time" SortExpression="EventDate">
                        <ItemTemplate>
                            <div class="event-details">
                                <strong><%# FormatDate(Eval("EventDate")) %></strong>
                                <small><%# FormatTime(Eval("StartTime")) %> - <%# FormatTime(Eval("EndTime")) %></small>
                            </div>
                        </ItemTemplate>
                    </asp:TemplateField>
                    
                    <asp:TemplateField HeaderText="Status" SortExpression="Status" ItemStyle-Width="120px">
                        <ItemTemplate>
                            <span class='<%# "status-badge status-" + Eval("Status").ToString().ToLower() %>'>
                                <%# Eval("Status") %>
                            </span>
                        </ItemTemplate>
                    </asp:TemplateField>
                    
                    <asp:TemplateField HeaderText="Payment" SortExpression="PaymentStatus" ItemStyle-Width="120px">
                        <ItemTemplate>
                            <span class='<%# "payment-status payment-" + Eval("PaymentStatus").ToString().ToLower() %>'>
                                <%# Eval("PaymentStatus") %>
                            </span>
                        </ItemTemplate>
                    </asp:TemplateField>
                    
                    <asp:TemplateField HeaderText="Amount" SortExpression="FinalPrice" ItemStyle-Width="100px">
                        <ItemTemplate>
                            <div class="price-badge">
                                <%# FormatCurrency(Eval("FinalPrice")) %>
                            </div>
                        </ItemTemplate>
                    </asp:TemplateField>
                    
                    <asp:TemplateField HeaderText="Actions" ItemStyle-Width="120px">
                        <ItemTemplate>
                            <div class="action-buttons">
                                <asp:Button ID="btnEdit" runat="server" 
                                    CommandName="EditBooking" 
                                    CommandArgument='<%# Eval("BookingID") %>'
                                    Text="Edit" 
                                    CssClass="action-btn btn-edit" 
                                    ToolTip="Edit booking status" />
                                    
                                <asp:Button ID="btnDelete" runat="server" 
                                    CommandName="DeleteBooking" 
                                    CommandArgument='<%# Eval("BookingID") %>'
                                    Text="Delete" 
                                    CssClass="action-btn btn-delete"
                                    ToolTip="Delete booking"
                                    OnClientClick="return confirm('Are you sure you want to delete this booking? This action cannot be undone.');" />
                            </div>
                        </ItemTemplate>
                    </asp:TemplateField>
                </Columns>
                
                <EmptyDataTemplate>
                    <div class="empty-grid-message">
                        <div class="empty-grid-icon">
                            <i class="fas fa-calendar-times"></i>
                        </div>
                        <h5>No bookings found</h5>
                        <p class="mb-4">No bookings match your current search criteria.</p>
                        <asp:Button ID="btnClearFilters" runat="server" Text="Clear Filters" CssClass="btn btn-primary" OnClick="btnReset_Click" />
                    </div>
                </EmptyDataTemplate>
            </asp:GridView>
        </div>
    </div>

    <script type="text/javascript">
        function showLoading() {
            document.getElementById('loadingOverlay').style.display = 'flex';
        }

        // Hide loading when page is fully loaded
        window.onload = function() {
            document.getElementById('loadingOverlay').style.display = 'none';
        }

        // Hide loading if there's an error
        window.onerror = function() {
            document.getElementById('loadingOverlay').style.display = 'none';
        }
    </script>
</asp:Content>