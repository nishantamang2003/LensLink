<%@ Page Title="My Bookings" Language="C#" MasterPageFile="~/Photographer/PhotographerSite.Master" AutoEventWireup="true" CodeBehind="MyBookings.aspx.cs" Inherits="LensLink_2.Photographer.MyBookings" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <style>
        .booking-card {
            background-color: white;
            border-radius: 10px;
            padding: 20px;
            box-shadow: 0 2px 8px rgba(0,0,0,0.1);
            margin-bottom: 20px;
            border: 1px solid #e0e0e0;
            transition: box-shadow 0.3s ease;
        }
        
        .booking-card:hover {
            box-shadow: 0 4px 12px rgba(0,0,0,0.15);
        }
        
        .booking-header {
            font-weight: 600;
            font-size: 1.3rem;
            margin-bottom: 15px;
            color: #2c3e50;
        }
        
        .booking-details {
            margin-bottom: 10px;
        }
        
        .booking-details strong {
            color: #34495e;
            margin-right: 8px;
        }
        
        .status-pill {
            padding: 6px 15px;
            border-radius: 25px;
            font-size: 0.85rem;
            font-weight: 600;
            color: white;
            display: inline-block;
            text-transform: uppercase;
            letter-spacing: 0.5px;
        }
        
        .status-pending { 
            background: linear-gradient(135deg, #f39c12, #e67e22); 
        }
        
        .status-confirmed { 
            background: linear-gradient(135deg, #27ae60, #2ecc71); 
        }
        
        .status-completed { 
            background: linear-gradient(135deg, #3498db, #2980b9); 
        }
        
        .status-cancelled { 
            background: linear-gradient(135deg, #e74c3c, #c0392b); 
        }
        
        .payment-status {
            font-size: 0.9rem;
            color: #7f8c8d;
            margin-top: 8px;
        }
        
        .no-bookings {
            text-align: center;
            padding: 40px;
            background: #f8f9fa;
            border-radius: 10px;
            color: #6c757d;
        }
        
        .page-header {
            margin-bottom: 30px;
            padding-bottom: 15px;
            border-bottom: 2px solid #e9ecef;
        }
        
        .refresh-btn {
            margin-bottom: 20px;
        }
        
        .booking-meta {
            display: flex;
            justify-content: space-between;
            align-items: flex-start;
            margin-bottom: 15px;
        }
        
        .booking-info {
            flex: 1;
        }
        
        .booking-status-section {
            text-align: right;
            min-width: 150px;
        }
        
        .price-info {
            background: #f8f9fa;
            padding: 10px;
            border-radius: 5px;
            margin-top: 10px;
        }
        
        .client-info {
            color: #6c757d;
            font-size: 0.9rem;
            margin-bottom: 10px;
        }
        
        @media (max-width: 768px) {
            .booking-meta {
                flex-direction: column;
            }
            
            .booking-status-section {
                text-align: left;
                margin-top: 15px;
                width: 100%;
            }
        }
    </style>
    
    <script>
        // Debug logging for page initialization
        console.log('MyBookings.aspx page loaded');

        document.addEventListener('DOMContentLoaded', function () {
            console.log('DOM Content Loaded for My Bookings page');

            // Check if repeater exists and has items
            var bookingCards = document.querySelectorAll('.booking-card');
            console.log('Found ' + bookingCards.length + ' booking cards on page');

            // Check if no bookings message is visible
            var noBookingsMsg = document.querySelector('.no-bookings');
            if (noBookingsMsg && noBookingsMsg.style.display !== 'none') {
                console.log('No bookings message is visible');
            }

            // Log repeater visibility
            var repeater = document.querySelector('[id*="rptBookings"]');
            if (repeater) {
                console.log('Repeater element found, visible:', repeater.style.display !== 'none');
            } else {
                console.warn('Repeater element not found');
            }

            // Add click event listeners for debugging
            var refreshBtn = document.querySelector('[id*="btnRefresh"]');
            if (refreshBtn) {
                refreshBtn.addEventListener('click', function () {
                    console.log('Refresh button clicked');
                });
            }
        });

        // Function to log booking actions
        function logBookingAction(action, bookingId) {
            console.log('Booking Action:', action, 'BookingID:', bookingId);
        }
    </script>
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <div class="container-fluid">
        <div class="page-header">
            <div class="d-flex justify-content-between align-items-center">
                <h2 class="mb-0">My Bookings</h2>
                <asp:Button ID="btnRefresh" runat="server" Text="Refresh" 
                    CssClass="btn btn-outline-primary refresh-btn" 
                    OnClick="btnRefresh_Click" />
            </div>
            <p class="text-muted mb-0">View all your confirmed and completed bookings</p>
        </div>

        <!-- Bookings Repeater -->
        <asp:Repeater ID="rptBookings" runat="server" 
            OnItemDataBound="rptBookings_ItemDataBound" 
            OnItemCommand="rptBookings_ItemCommand">
            <ItemTemplate>
                <div class="booking-card" data-booking-id='<%# Eval("BookingID") %>'>
                    <div class="booking-meta">
                        <div class="booking-info">
                            <div class="booking-header"><%# Eval("EventType") ?? "Photography Session" %></div>
                            
                            <!-- Client Information -->
                            <div class="client-info">
                                <i class="fas fa-user"></i>
                                <asp:Label ID="lblClientName" runat="server" Text="Loading..."></asp:Label>
                            </div>
                            
                            <!-- Event Details -->
                            <div class="booking-details">
                                <strong><i class="fas fa-calendar"></i> Date:</strong>
                                <asp:Label ID="lblEventDate" runat="server" Text='<%# Eval("EventDate", "{0:dddd, MMMM dd, yyyy}") %>'></asp:Label>
                            </div>
                            
                            <div class="booking-details">
                                <strong><i class="fas fa-clock"></i> Time:</strong>
                                <asp:Label ID="lblEventTime" runat="server" Text="Loading..."></asp:Label>
                            </div>
                            
                            <div class="booking-details">
                                <strong><i class="fas fa-map-marker-alt"></i> Location:</strong>
                                <%# Eval("Location") ?? "Location TBD" %>
                            </div>
                            
                            <!-- Description if available -->
                            <%# !string.IsNullOrEmpty(Eval("Description") as string) ? "<div class='booking-details'><strong><i class='fas fa-info-circle'></i> Description:</strong> " + Eval("Description") + "</div>" : "" %>
                        </div>
                        
                        <div class="booking-status-section">
                            <asp:Label ID="lblStatus" runat="server" CssClass="status-pill"></asp:Label>
                            <div class="payment-status">
                                <strong>Payment:</strong> <%# Eval("PaymentStatus") ?? "Pending" %>
                            </div>
                            <div class="payment-status">
                                <strong>Booked:</strong> <%# Eval("BookingDate", "{0:MMM dd, yyyy}") %>
                            </div>
                        </div>
                    </div>
                    
                    <!-- Price Information -->
                    <div class="price-info">
                        <div class="row">
                            <div class="col-md-4">
                                <small class="text-muted">Client Budget:</small><br>
                                <strong><%# Eval("ClientBudget") != DBNull.Value ? "NPR " + Convert.ToDecimal(Eval("ClientBudget")).ToString("N2") : "Not specified" %></strong>
                            </div>
                            <div class="col-md-4">
                                <small class="text-muted">Your Quote:</small><br>
                                <strong class="text-primary">
                                    <asp:Label ID="lblPrice" runat="server" Text="Loading..."></asp:Label>
                                </strong>
                            </div>
                            <div class="col-md-4">
                                <small class="text-muted">Final Price:</small><br>
                                <strong class="text-success"><%# Eval("FinalPrice") != DBNull.Value ? "NPR " + Convert.ToDecimal(Eval("FinalPrice")).ToString("N2") : "TBD" %></strong>
                            </div>
                        </div>
                    </div>
                    
                    <!-- Action Buttons -->
      
                            
                        <!-- Show Mark Complete button only for Confirmed bookings -->
                        <asp:Button ID="btnMarkCompleted" runat="server" 
                            Text="Mark Completed" 
                            CssClass="btn btn-success btn-sm"
                            CommandName="MarkCompleted" 
                            CommandArgument='<%# Eval("BookingID") %>'
                            Visible='<%# Eval("Status").ToString().ToLower() == "confirmed" %>'
                            OnClientClick='<%# "logBookingAction(\"MarkCompleted\", " + Eval("BookingID") + "); return confirm(\"Are you sure you want to mark this booking as completed?\");" %>' />
                    </div>
                </div>
            </ItemTemplate>
        </asp:Repeater>

        <!-- No Bookings Message -->
        <div class="no-bookings" runat="server" id="divNoBookings">
            <asp:Label ID="lblNoBookings" runat="server" 
                Text="You don't have any confirmed bookings yet." 
                Visible="false" 
                CssClass="lead"></asp:Label>
            <div class="mt-3" runat="server" id="divNoBookingsHelp" visible="false">
                <p class="text-muted">Accepted booking requests will appear here.</p>
                <a href="BookingRequests.aspx" class="btn btn-primary">
                    <i class="fas fa-inbox"></i> Check Booking Requests
                </a>
            </div>
        </div>
    </div>
    
    <!-- Debug Information -->
    <script>
        // Additional debugging after page load
        window.addEventListener('load', function () {
            console.log('Window fully loaded for My Bookings page');

            // Check ASP.NET controls
            var controls = {
                repeater: document.querySelector('[id*="rptBookings"]'),
                noBookingsLabel: document.querySelector('[id*="lblNoBookings"]'),
                refreshButton: document.querySelector('[id*="btnRefresh"]')
            };

            Object.keys(controls).forEach(function (key) {
                console.log(key + ' element:', controls[key] ? 'Found' : 'Not Found');
            });

            // Count visible booking cards
            var visibleCards = document.querySelectorAll('.booking-card:not([style*="display: none"])');
            console.log('Visible booking cards:', visibleCards.length);

            // Log any JavaScript errors
            window.addEventListener('error', function (e) {
                console.error('JavaScript error on My Bookings page:', e.error);
            });
        });
    </script>
</asp:Content>