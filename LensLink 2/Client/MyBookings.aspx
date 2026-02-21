<%@ Page Title="My Bookings" Language="C#" MasterPageFile="~/Client/ClientSite.Master" AutoEventWireup="true" CodeBehind="MyBookings.aspx.cs" Inherits="LensLink_2.Client.MyBookings" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <!-- Bootstrap CSS -->
    <link href="https://cdn.jsdelivr.net/npm/bootstrap@5.3.2/dist/css/bootstrap.min.css" rel="stylesheet" integrity="sha384-T3c6CoIi6uLrA9TneNEoa7RxnatzjcDSCmG1MXxSR1GAsXEV/Dwwykc2MPK8M2HN" crossorigin="anonymous">
    
    <style>
        .booking-card {
            border: 1px solid #dee2e6;
            border-radius: 8px;
            transition: all 0.3s ease;
            background: white;
            box-shadow: 0 1px 3px rgba(0,0,0,0.1);
        }
        
        .booking-card:hover {
            box-shadow: 0 4px 12px rgba(0,0,0,0.15);
            transform: translateY(-2px);
        }
        
        .status-badge {
            font-size: 0.85rem;
            padding: 0.4rem 0.8rem;
            border-radius: 20px;
            font-weight: 600;
        }
        
        .status-pending {
            background-color: #fff3cd;
            color: #856404;
            border: 1px solid #ffeaa7;
        }
        
        .status-confirmed {
            background-color: #d4edda;
            color: #155724;
            border: 1px solid #c3e6cb;
        }
        
        .status-completed {
            background-color: #cce5ff;
            color: #004085;
            border: 1px solid #b3d9ff;
        }
        
        .status-cancelled {
            background-color: #f8d7da;
            color: #721c24;
            border: 1px solid #f5c6cb;
        }
        
        .payment-paid {
            color: #28a745;
            font-weight: 600;
        }
        
        .payment-pending {
            color: #ffc107;
            font-weight: 600;
        }
        
        .payment-failed {
            color: #dc3545;
            font-weight: 600;
        }
        
        .booking-header {
            background: linear-gradient(135deg, #667eea 0%, #764ba2 100%);
            color: white;
            border-radius: 8px 8px 0 0;
        }
        
        .filter-section {
            background: white;
            border-radius: 8px;
            box-shadow: 0 1px 3px rgba(0,0,0,0.1);
        }
        
        .empty-state {
            text-align: center;
            padding: 3rem;
            color: #6c757d;
        }
        
        .empty-state i {
            font-size: 4rem;
            margin-bottom: 1rem;
            opacity: 0.5;
        }
        
        .photographer-info {
            display: flex;
            align-items: center;
            margin-bottom: 0.5rem;
        }
        
        .photographer-avatar {
            width: 40px;
            height: 40px;
            border-radius: 50%;
            background: linear-gradient(135deg, #667eea 0%, #764ba2 100%);
            display: flex;
            align-items: center;
            justify-content: center;
            color: white;
            font-weight: bold;
            margin-right: 0.75rem;
        }
        
        .btn-sm-custom {
            padding: 0.25rem 0.75rem;
            font-size: 0.875rem;
        }

        .info-highlight {
            background: #f8f9fa;
            border-left: 4px solid #007bff;
            padding: 1rem;
            margin: 1rem 0;
            border-radius: 0 4px 4px 0;
        }
        
        .star-rating {
            display: flex;
            gap: 5px;
            margin-bottom: 5px;
        }

        .star {
            font-size: 24px;
            color: #ddd;
            cursor: pointer;
            transition: color 0.2s;
            user-select: none;
        }

        .star:hover,
        .star.active {
            color: #ffd700;
        }

        .star.hover {
            color: #ffed4e;
        }

        .modal-backdrop {
            z-index: 1040;
        }
        
        .modal {
            z-index: 1050;
        }

        /* Payment Modal Styles */
        .payment-method-card {
            border: 2px solid #e9ecef;
            border-radius: 8px;
            padding: 15px;
            cursor: pointer;
            transition: all 0.3s ease;
            margin-bottom: 10px;
        }

        .payment-method-card:hover {
            border-color: #007bff;
            background-color: #f8f9fa;
        }

        .payment-method-card.selected {
            border-color: #007bff;
            background-color: #e3f2fd;
        }

        .payment-method-icon {
            font-size: 2rem;
            margin-bottom: 10px;
        }

        .amount-display {
            background: linear-gradient(135deg, #667eea 0%, #764ba2 100%);
            color: white;
            padding: 20px;
            border-radius: 8px;
            text-align: center;
            margin-bottom: 20px;
        }

        .success-animation {
            font-size: 4rem;
            color: #28a745;
            animation: bounce 1s;
        }

        @keyframes bounce {
            0%, 20%, 50%, 80%, 100% {
                transform: translateY(0);
            }
            40% {
                transform: translateY(-30px);
            }
            60% {
                transform: translateY(-15px);
            }
        }
    </style>
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">
    <!-- Alert Message Panel -->
    <asp:Panel ID="pnlMessage" runat="server" Visible="false" CssClass="alert alert-info alert-dismissible fade show">
        <asp:Label ID="lblMessage" runat="server"></asp:Label>
        <button type="button" class="btn-close" data-bs-dismiss="alert" aria-label="Close"></button>
    </asp:Panel>

    <div class="row">
        <div class="col-12">
            <div class="d-flex justify-content-between align-items-center mb-4">
                <h2><i class="fas fa-calendar-alt me-2"></i>My Bookings</h2>
                <div>
                    <a href="FindPhotographers.aspx" class="btn btn-primary">
                        <i class="fas fa-plus me-1"></i>Book New Session
                    </a>
                </div>
            </div>
            
            <!-- Information Banner -->
            <div class="info-highlight">
                <h6><i class="fas fa-info-circle me-2"></i>About My Bookings</h6>
                <p class="mb-0">This page shows your <strong>confirmed and completed</strong> photography sessions.</p>
            </div>
        </div>
    </div>

    <!-- Filter Section -->
    <div class="row mb-4">
        <div class="col-12">
            <div class="filter-section p-3">
                <div class="row align-items-center">
                    <div class="col-md-3">
                        <label class="form-label fw-bold">Filter by Status:</label>
                        <asp:DropDownList ID="ddlStatusFilter" runat="server" CssClass="form-select" AutoPostBack="true" OnSelectedIndexChanged="ddlStatusFilter_SelectedIndexChanged">
                            <asp:ListItem Value="" Text="All Bookings" Selected="True" />
                            <asp:ListItem Value="Confirmed" Text="Confirmed" />
                            <asp:ListItem Value="Completed" Text="Completed" />
                        </asp:DropDownList>
                    </div>
                    <div class="col-md-3">
                        <label class="form-label fw-bold">Payment Status:</label>
                        <asp:DropDownList ID="ddlPaymentFilter" runat="server" CssClass="form-select" AutoPostBack="true" OnSelectedIndexChanged="ddlPaymentFilter_SelectedIndexChanged">
                            <asp:ListItem Value="" Text="All Payments" Selected="True" />
                            <asp:ListItem Value="Paid" Text="Paid" />
                            <asp:ListItem Value="Pending" Text="Pending" />
                            <asp:ListItem Value="Failed" Text="Failed" />
                        </asp:DropDownList>
                    </div>
                    <div class="col-md-4">
                        <label class="form-label fw-bold">Search:</label>
                        <div class="input-group">
                            <asp:TextBox ID="txtSearch" runat="server" CssClass="form-control" placeholder="Search by photographer, event type, or location..." />
                            <asp:Button ID="btnSearch" runat="server" CssClass="btn btn-outline-secondary" Text="Search" OnClick="btnSearch_Click" />
                        </div>
                    </div>
                    <div class="col-md-2">
                        <label class="form-label fw-bold">&nbsp;</label>
                        <asp:Button ID="btnClearFilters" runat="server" CssClass="btn btn-outline-primary w-100" Text="Clear Filters" OnClick="btnClearFilters_Click" />
                    </div>
                </div>
            </div>
        </div>
    </div>

    <!-- Bookings List -->
    <div class="row">
        <div class="col-12">
            <asp:Panel ID="pnlNoBookings" runat="server" Visible="false">
                <div class="empty-state">
                    <i class="fas fa-calendar-times"></i>
                    <h4>No Confirmed Bookings Found</h4>
                    <p class="mb-3">You don't have any confirmed or completed bookings yet, or no bookings match your current filters.</p>
                    <div>
                        <a href="FindPhotographers.aspx" class="btn btn-primary">
                            <i class="fas fa-search me-1"></i>Find Photographers
                        </a>
                    </div>
                </div>
            </asp:Panel>

            <asp:Repeater ID="rptBookings" runat="server" OnItemCommand="rptBookings_ItemCommand">
                <ItemTemplate>
                    <div class="booking-card mb-4">
                        <div class="booking-header p-3">
                            <div class="row align-items-center">
                                <div class="col-md-8">
                                    <h5 class="mb-1">
                                        <i class="fas fa-camera me-2"></i>
                                        <%# Eval("EventType") ?? "Photography Session" %>
                                    </h5>
                                    <p class="mb-0 opacity-75">
                                        <i class="fas fa-calendar me-1"></i>
                                        <%# Convert.ToDateTime(Eval("EventDate")).ToString("dddd, MMMM dd, yyyy") %>
                                        <%# Eval("StartTime") != DBNull.Value || Eval("Duration") != DBNull.Value ? 
                                            "<i class=\"fas fa-clock ms-3 me-1\"></i>" + GetTimeDisplay(Eval("StartTime"), Eval("EndTime"), Eval("Duration")) : "" %>
                                    </p>
                                </div>
                                <div class="col-md-4 text-end">
                                    <span class="status-badge status-<%# Eval("Status").ToString().ToLower() %>">
                                        <%# Eval("Status") %>
                                    </span>
                                </div>
                            </div>
                        </div>

                        <div class="p-3">
                            <div class="row">
                                <div class="col-md-8">
                                    <!-- Photographer Info -->
                                    <div class="photographer-info">
                                        <div class="photographer-avatar">
                                            <%# GetPhotographerInitials(Eval("PhotographerName").ToString()) %>
                                        </div>
                                        <div>
                                            <h6 class="mb-0"><%# Eval("PhotographerName") %></h6>
                                            <small class="text-muted">Professional Photographer</small>
                                        </div>
                                    </div>

                                    <!-- Event Details -->
                                    <div class="mb-2">
                                        <strong><i class="fas fa-map-marker-alt me-1 text-primary"></i>Location:</strong>
                                        <%# Eval("Location") %>
                                    </div>

                                    <%# !string.IsNullOrEmpty(Eval("Description").ToString()) ? 
                                        "<div class=\"mb-2\"><strong><i class=\"fas fa-info-circle me-1 text-primary\"></i>Description:</strong> " + 
                                        (Eval("Description").ToString().Length > 100 ? 
                                            Eval("Description").ToString().Substring(0, 100) + "..." : 
                                            Eval("Description").ToString()) + "</div>" : "" %>

                                    <%# !string.IsNullOrEmpty(Eval("SpecialRequests").ToString()) ? 
                                        "<div class=\"mb-2\"><strong><i class=\"fas fa-clipboard-list me-1 text-primary\"></i>Special Requests:</strong> " + 
                                        Eval("SpecialRequests") + "</div>" : "" %>

                                    <%# !string.IsNullOrEmpty(Eval("CategoryName").ToString()) ? 
                                        "<div class=\"mb-2\"><strong><i class=\"fas fa-tag me-1 text-primary\"></i>Category:</strong> " + 
                                        Eval("CategoryName") + "</div>" : "" %>
                                </div>

                                <div class="col-md-4">
                                    <div class="text-end">
                                        <!-- Pricing Info -->
                                        <%# Eval("FinalPrice") != DBNull.Value ? 
                                            "<div class=\"mb-2\"><strong class=\"text-success\">Final Price: $" + Convert.ToDecimal(Eval("FinalPrice")).ToString("F2") + "</strong></div>" :
                                            (Eval("QuotedPrice") != DBNull.Value ? 
                                                "<div class=\"mb-2\"><strong class=\"text-info\">Quoted: $" + Convert.ToDecimal(Eval("QuotedPrice")).ToString("F2") + "</strong></div>" :
                                                (Eval("ClientBudget") != DBNull.Value ? 
                                                    "<div class=\"mb-2\"><strong class=\"text-muted\">Budget: $" + Convert.ToDecimal(Eval("ClientBudget")).ToString("F2") + "</strong></div>" : "")) %>

                                        <!-- Payment Status -->
                                        <div class="mb-3">
                                            <span class="payment-<%# Eval("PaymentStatus").ToString().ToLower() %>">
                                                <i class="fas fa-credit-card me-1"></i>
                                                <%# Eval("PaymentStatus") %>
                                            </span>
                                        </div>

                                        <!-- Action Buttons -->
                                        <div class="mb-3">
                                            <!-- Pay Now Button for Confirmed/Completed + Pending Payment -->
                                            <button type="button" class="btn btn-success btn-sm-custom me-2 pay-now-btn" 
                                                data-booking-id='<%# Eval("BookingID") %>'
                                                data-amount='<%# Eval("FinalPrice") != DBNull.Value ? Convert.ToDecimal(Eval("FinalPrice")).ToString("F2") : 
             (Eval("QuotedPrice") != DBNull.Value ? Convert.ToDecimal(Eval("QuotedPrice")).ToString("F2") : 
             (Eval("ClientBudget") != DBNull.Value ? Convert.ToDecimal(Eval("ClientBudget")).ToString("F2") : "0.00")) %>'
                                                data-photographer='<%# Eval("PhotographerName") %>'
                                                data-event='<%# Eval("EventType") ?? "Photography Session" %>'
                                                style='<%# (Eval("Status").ToString() == "Confirmed" || Eval("Status").ToString() == "Completed") && 
                                                           Eval("PaymentStatus").ToString() == "Pending" ? "display: inline-block;" : "display: none;" %>'>
                                                💳 Pay Now
                                            </button>

                                            <!-- Rate Now Button for Completed Status -->
                                            <button type="button" class="btn btn-warning btn-sm-custom me-2 rate-booking-btn" 
                                                data-booking-id='<%# Eval("BookingID") %>'
                                                style='<%# Eval("Status").ToString() == "Completed" ? "display: inline-block;" : "display: none;" %>'>
                                                ⭐ Rate Now
                                            </button>

                                            <!-- Cancel Button for Confirmed + Future Date -->
                                            <asp:Button ID="btnCancel" runat="server" 
                                                CssClass="btn btn-outline-danger btn-sm-custom" 
                                                Text="Cancel" 
                                                CommandName="Cancel" 
                                                CommandArgument='<%# Eval("BookingID") %>' 
                                                OnClientClick="return confirm('Are you sure you want to cancel this booking?');" 
                                                Visible='<%# Eval("Status").ToString() == "Confirmed" && DateTime.Parse(Eval("EventDate").ToString()) > DateTime.Now.AddDays(1) %>' />
                                        </div>

                                        <!-- Booking Timeline Info -->
                                        <div class="mt-3 small text-muted">
                                            <%# Eval("BookingDate") != DBNull.Value ? 
                                                "<div><i class=\"fas fa-plus-circle me-1\"></i>Booked: " + Convert.ToDateTime(Eval("BookingDate")).ToString("MMM dd, yyyy") + "</div>" : "" %>
                                            
                                            <%# Eval("ConfirmedAt") != DBNull.Value ? 
                                                "<div><i class=\"fas fa-check-circle me-1\"></i>Confirmed: " + Convert.ToDateTime(Eval("ConfirmedAt")).ToString("MMM dd, yyyy") + "</div>" : "" %>
                                            
                                            <%# Eval("CompletedAt") != DBNull.Value ? 
                                                "<div><i class=\"fas fa-flag-checkered me-1\"></i>Completed: " + Convert.ToDateTime(Eval("CompletedAt")).ToString("MMM dd, yyyy") + "</div>" : "" %>
                                            
                                            <%# Eval("CancelledAt") != DBNull.Value ? 
                                                "<div><i class=\"fas fa-times-circle me-1\"></i>Cancelled: " + Convert.ToDateTime(Eval("CancelledAt")).ToString("MMM dd, yyyy") + "</div>" : "" %>
                                        </div>
                                    </div>
                                </div>
                            </div>
                        </div>
                    </div>
                </ItemTemplate>
            </asp:Repeater>
        </div>
    </div>

    <!-- Rating Modal -->
    <div class="modal fade" id="ratingModal" tabindex="-1" aria-labelledby="ratingModalLabel" aria-hidden="true">
        <div class="modal-dialog">
            <div class="modal-content">
                <div class="modal-header">
                    <h5 class="modal-title" id="ratingModalLabel">Rate Your Photography Session</h5>
                    <button type="button" class="btn-close" data-bs-dismiss="modal" aria-label="Close"></button>
                </div>
                <div class="modal-body">
                    <asp:HiddenField ID="hdnBookingID" runat="server" />
                    
                    <!-- Overall Rating -->
                    <div class="mb-3">
                        <label class="form-label fw-bold">Overall Rating</label>
                        <div class="star-rating" data-rating="0" data-field="overall">
                            <span class="star" data-value="1">★</span>
                            <span class="star" data-value="2">★</span>
                            <span class="star" data-value="3">★</span>
                            <span class="star" data-value="4">★</span>
                            <span class="star" data-value="5">★</span>
                        </div>
                        <asp:HiddenField ID="hdnOverallRating" runat="server" />
                    </div>

                    <!-- Communication Rating -->
                    <div class="mb-3">
                        <label class="form-label fw-bold">Communication</label>
                        <div class="star-rating" data-rating="0" data-field="communication">
                            <span class="star" data-value="1">★</span>
                            <span class="star" data-value="2">★</span>
                            <span class="star" data-value="3">★</span>
                            <span class="star" data-value="4">★</span>
                            <span class="star" data-value="5">★</span>
                        </div>
                        <asp:HiddenField ID="hdnCommunicationRating" runat="server" />
                    </div>

                    <!-- Quality Rating -->
                    <div class="mb-3">
                        <label class="form-label fw-bold">Photo Quality</label>
                        <div class="star-rating" data-rating="0" data-field="quality">
                            <span class="star" data-value="1">★</span>
                            <span class="star" data-value="2">★</span>
                            <span class="star" data-value="3">★</span>
                            <span class="star" data-value="4">★</span>
                            <span class="star" data-value="5">★</span>
                        </div>
                        <asp:HiddenField ID="hdnQualityRating" runat="server" />
                    </div>

                    <!-- Timeliness Rating -->
                    <div class="mb-3">
                        <label class="form-label fw-bold">Timeliness</label>
                        <div class="star-rating" data-rating="0" data-field="timeliness">
                            <span class="star" data-value="1">★</span>
                            <span class="star" data-value="2">★</span>
                            <span class="star" data-value="3">★</span>
                            <span class="star" data-value="4">★</span>
                            <span class="star" data-value="5">★</span>
                        </div>
                        <asp:HiddenField ID="hdnTimelinessRating" runat="server" />
                    </div>

                    <!-- Value Rating -->
                    <div class="mb-3">
                        <label class="form-label fw-bold">Value for Money</label>
                        <div class="star-rating" data-rating="0" data-field="value">
                            <span class="star" data-value="1">★</span>
                            <span class="star" data-value="2">★</span>
                            <span class="star" data-value="3">★</span>
                            <span class="star" data-value="4">★</span>
                            <span class="star" data-value="5">★</span>
                        </div>
                        <asp:HiddenField ID="hdnValueRating" runat="server" />
                    </div>

                    <!-- Review Title -->
                    <div class="mb-3">
                        <label class="form-label fw-bold">Review Title</label>
                        <asp:TextBox ID="txtReviewTitle" runat="server" CssClass="form-control" MaxLength="200" placeholder="Brief title for your review..." />
                    </div>

                    <!-- Review Content -->
                    <div class="mb-3">
                        <label class="form-label fw-bold">Your Review</label>
                        <asp:TextBox ID="txtReviewContent" runat="server" CssClass="form-control" TextMode="MultiLine" Rows="4" placeholder="Share your experience..." />
                    </div>
                </div>
                <div class="modal-footer">
                    <button type="button" class="btn btn-secondary" data-bs-dismiss="modal">Cancel</button>
                    <asp:Button ID="btnSubmitRating" runat="server" CssClass="btn btn-primary" Text="Submit Rating" OnClick="btnSubmitRating_Click" />
                </div>
            </div>
        </div>
    </div>

    <!-- Payment Modal -->
    <div class="modal fade" id="paymentModal" tabindex="-1" aria-labelledby="paymentModalLabel" aria-hidden="true">
        <div class="modal-dialog modal-lg">
            <div class="modal-content">
                <div class="modal-header">
                    <h5 class="modal-title" id="paymentModalLabel">💳 Complete Payment</h5>
                    <button type="button" class="btn-close" data-bs-dismiss="modal" aria-label="Close"></button>
                </div>
                <div class="modal-body" id="paymentModalBody">
                    <asp:HiddenField ID="hdnPaymentBookingID" runat="server" />
                    <asp:HiddenField ID="hdnPaymentAmount" runat="server" />
                    
                    <!-- Payment Summary -->
                    <div class="amount-display">
                        <h3 class="mb-1">Payment Summary</h3>
                        <p class="mb-2" id="eventDetails">Photography Session</p>
                        <h2 class="mb-0" id="totalAmount">$0.00</h2>
                    </div>

                    <!-- Payment Methods -->
                    <h6 class="mb-3">Select Payment Method</h6>
                    <div class="row">
                        <div class="col-md-4">
                            <div class="payment-method-card text-center" data-method="online">
                                <div class="payment-method-icon">💻</div>
                                <h6>Online Payment</h6>
                                <small class="text-muted">Credit/Debit Card</small>
                            </div>
                        </div>
                        <div class="col-md-4">
                            <div class="payment-method-card text-center" data-method="check">
                                <div class="payment-method-icon">🏦</div>
                                <h6>Bank Transfer</h6>
                                <small class="text-muted">Check/Wire Transfer</small>
                            </div>
                        </div>
                        <div class="col-md-4">
                            <div class="payment-method-card text-center" data-method="cash">
                                <div class="payment-method-icon">💵</div>
                                <h6>Cash Payment</h6>
                                <small class="text-muted">Pay in Person</small>
                            </div>
                        </div>
                    </div>

                    <asp:HiddenField ID="hdnSelectedPaymentMethod" runat="server" />

                    <!-- Payment Method Details -->
                    <div id="paymentDetails" class="mt-4" style="display: none;">
                        <div class="alert alert-info">
                            <h6><i class="fas fa-info-circle me-2"></i>Payment Instructions</h6>
                            <div id="paymentInstructions"></div>
                        </div>
                    </div>
                </div>
                <div class="modal-footer">
                    <button type="button" class="btn btn-secondary" data-bs-dismiss="modal">Cancel</button>
                    <asp:Button ID="btnProcessPayment" runat="server" CssClass="btn btn-success" Text="Send Payment" OnClick="btnProcessPayment_Click" />
                </div>
            </div>
        </div>
    </div>

    <!-- Payment Success Modal -->
    <div class="modal fade" id="paymentSuccessModal" tabindex="-1" aria-labelledby="paymentSuccessModalLabel" aria-hidden="true">
        <div class="modal-dialog">
            <div class="modal-content">
                <div class="modal-body text-center py-5">
                    <div class="success-animation mb-4">✅</div>
                    <h3 class="text-success mb-3">Payment Successful!</h3>
                    <p class="mb-4">Your payment has been processed successfully. Thank you for choosing our service!</p>
                    <button type="button" class="btn btn-primary" data-bs-dismiss="modal">Close</button>
                </div>
            </div>
        </div>
    </div>

    <!-- Scripts - Load in proper order -->
    <script src="https://code.jquery.com/jquery-3.7.1.min.js" integrity="sha256-/JqT3SQfawRcv/BIHPThkBvs0OEvtFFmqPF/lYI/Cxo=" crossorigin="anonymous"></script>
    <script src="https://cdn.jsdelivr.net/npm/bootstrap@5.3.2/dist/js/bootstrap.bundle.min.js" integrity="sha384-C6RzsynM9kWDrMNeT87bh95OGNyZPhcTNXj1NW7RuBCsyN/o0jlpcV8Qyq46cDfL" crossorigin="anonymous"></script>
    
    <script type="text/javascript">
        $(document).ready(function () {
            console.log("=== CLIENT MYBOOKINGS PAGE LOAD STARTED ===");

            // Check if required libraries are loaded
            if (typeof jQuery === 'undefined') {
                console.error("jQuery not loaded!");
                return;
            }

            if (typeof bootstrap === 'undefined') {
                console.error("Bootstrap not loaded!");
                return;
            }

            console.log("jQuery version:", $.fn.jquery);
            console.log("Bootstrap loaded successfully");

            // Star rating functionality
            $('.star-rating').each(function () {
                var $rating = $(this);
                var $stars = $rating.find('.star');

                $stars.hover(function () {
                    var value = $(this).data('value');
                    $stars.removeClass('hover active');
                    $stars.slice(0, value).addClass('hover');
                }, function () {
                    $stars.removeClass('hover');
                    var currentRating = $rating.data('rating');
                    $stars.removeClass('active');
                    $stars.slice(0, currentRating).addClass('active');
                });

                $stars.click(function () {
                    var value = $(this).data('value');
                    var field = $rating.data('field');

                    $rating.data('rating', value);
                    $stars.removeClass('active');
                    $stars.slice(0, value).addClass('active');

                    // Update corresponding hidden field
                    switch (field) {
                        case 'overall':
                            $('#<%= hdnOverallRating.ClientID %>').val(value);
                            break;
                        case 'communication':
                            $('#<%= hdnCommunicationRating.ClientID %>').val(value);
                            break;
                        case 'quality':
                            $('#<%= hdnQualityRating.ClientID %>').val(value);
                            break;
                        case 'timeliness':
                            $('#<%= hdnTimelinessRating.ClientID %>').val(value);
                            break;
                        case 'value':
                            $('#<%= hdnValueRating.ClientID %>').val(value);
                            break;
                    }
                    console.log('Rating set:', field, value);
                });
            });

            // Handle Rate Now button clicks
            $('.rate-booking-btn').on('click', function (e) {
                e.preventDefault();
                var bookingId = $(this).data('booking-id');
                console.log('Rate button clicked for booking:', bookingId);

                // Set the booking ID in the hidden field
                $('#<%= hdnBookingID.ClientID %>').val(bookingId);

                // Reset all ratings
                $('.star-rating').each(function () {
                    $(this).data('rating', 0);
                    $(this).find('.star').removeClass('active hover');
                });

                // Clear form fields
                $('#<%= txtReviewTitle.ClientID %>').val('');
                $('#<%= txtReviewContent.ClientID %>').val('');

                // Clear hidden rating fields
                $('#<%= hdnOverallRating.ClientID %>').val('');
                $('#<%= hdnCommunicationRating.ClientID %>').val('');
                $('#<%= hdnQualityRating.ClientID %>').val('');
                $('#<%= hdnTimelinessRating.ClientID %>').val('');
                $('#<%= hdnValueRating.ClientID %>').val('');
                
                // Show the modal using Bootstrap 5 syntax
                try {
                    var ratingModal = new bootstrap.Modal(document.getElementById('ratingModal'));
                    ratingModal.show();
                    console.log('Modal shown successfully');
                } catch (error) {
                    console.error('Error showing modal:', error);
                }
            });

            // Handle Pay Now button clicks
            $('.pay-now-btn').on('click', function(e) {
                e.preventDefault();
                var bookingId = $(this).data('booking-id');
                var amount = $(this).data('amount');
                var photographer = $(this).data('photographer');
                var eventType = $(this).data('event');
                
                console.log('Pay Now button clicked for booking:', bookingId, 'Amount:', amount);
                
                // Set payment data
                $('#<%= hdnPaymentBookingID.ClientID %>').val(bookingId);
                $('#<%= hdnPaymentAmount.ClientID %>').val(amount);
                
                // Update payment summary
                $('#eventDetails').text(eventType + ' with ' + photographer);
                $('#totalAmount').text('$' + amount);
                
                // Reset payment method selection
                $('.payment-method-card').removeClass('selected');
                $('#paymentDetails').hide();
                $('#<%= hdnSelectedPaymentMethod.ClientID %>').val('');
                
                // Show payment modal
                try {
                    var paymentModal = new bootstrap.Modal(document.getElementById('paymentModal'));
                    paymentModal.show();
                    console.log('Payment modal shown successfully');
                } catch (error) {
                    console.error('Error showing payment modal:', error);
                }
            });

            // Handle payment method selection
            $('.payment-method-card').on('click', function() {
                // Remove selection from all cards
                $('.payment-method-card').removeClass('selected');
                
                // Add selection to clicked card
                $(this).addClass('selected');
                
                // Get selected method
                var method = $(this).data('method');
                $('#<%= hdnSelectedPaymentMethod.ClientID %>').val(method);
                
                // Show payment instructions
                showPaymentInstructions(method);
                
                console.log('Payment method selected:', method);
            });

            function showPaymentInstructions(method) {
                var instructions = '';
                
                switch(method) {
                    case 'online':
                        instructions = '<p><strong>Online Payment:</strong></p>' +
                                     '<ul>' +
                                     '<li>You will be redirected to our secure payment gateway</li>' +
                                     '<li>We accept all major credit and debit cards</li>' +
                                     '<li>Your payment will be processed instantly</li>' +
                                     '<li>You will receive a confirmation email</li>' +
                                     '</ul>';
                        break;
                    case 'check':
                        instructions = '<p><strong>Bank Transfer Instructions:</strong></p>' +
                                     '<ul>' +
                                     '<li>Bank Name: LensLink Photography Services</li>' +
                                     '<li>Account Number: 1234567890</li>' +
                                     '<li>Routing Number: 987654321</li>' +
                                     '<li>Reference: Booking ID #' + $('#<%= hdnPaymentBookingID.ClientID %>').val() + '</li>' +
                                     '<li>Please allow 2-3 business days for processing</li>' +
                                     '</ul>';
                        break;
                    case 'cash':
                        instructions = '<p><strong>Cash Payment Instructions:</strong></p>' +
                                     '<ul>' +
                                     '<li>Pay directly to your photographer on the day of the session</li>' +
                                     '<li>Please bring exact amount: $' + $('#<%= hdnPaymentAmount.ClientID %>').val() + '</li>' +
                                     '<li>Request a receipt for your records</li>' +
                                     '<li>Payment must be completed before the session begins</li>' +
                                     '</ul>';
                        break;
                }
                
                $('#paymentInstructions').html(instructions);
                $('#paymentDetails').slideDown();
            }

            console.log("=== CLIENT MYBOOKINGS PAGE LOAD COMPLETED ===");
        });

        // Function to be called from server-side for RateNow command
        function showRatingModal(bookingId) {
            console.log('Processing command: RateNow for BookingID:', bookingId);
            
            // Set the booking ID
            $('#<%= hdnBookingID.ClientID %>').val(bookingId);

            // Reset ratings
            $('.star-rating').each(function () {
                $(this).data('rating', 0);
                $(this).find('.star').removeClass('active hover');
            });

            // Show modal
            try {
                var ratingModal = new bootstrap.Modal(document.getElementById('ratingModal'));
                ratingModal.show();
                console.log('Modal displayed for booking:', bookingId);
            } catch (error) {
                console.error('Error in showRatingModal:', error);
            }
        }

        // Function to show payment success modal from server-side
        function showPaymentSuccess() {
            // Hide payment modal if open
            var paymentModal = bootstrap.Modal.getInstance(document.getElementById('paymentModal'));
            if (paymentModal) {
                paymentModal.hide();
            }

            // Show success modal
            setTimeout(function () {
                var successModal = new bootstrap.Modal(document.getElementById('paymentSuccessModal'));
                successModal.show();

                // Auto close after 3 seconds
                setTimeout(function () {
                    successModal.hide();
                    // Refresh page to update payment status
                    window.location.reload();
                }, 3000);
            }, 500);
        }
    </script>
</asp:Content>