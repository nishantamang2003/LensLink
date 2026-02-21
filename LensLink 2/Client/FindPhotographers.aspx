<%@ Page Title="Find Photographers" Language="C#" MasterPageFile="~/Client/ClientSite.Master" AutoEventWireup="true" CodeFile="FindPhotographers.aspx.cs" Inherits="LensLink_2.Client.FindPhotographers" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <style>
        .booking-modal .modal-dialog {
            max-width: 700px;
        }
        
        .booking-form-section {
            margin-bottom: 25px;
            padding-bottom: 20px;
            border-bottom: 1px solid #e9ecef;
        }
        
        .booking-form-section:last-child {
            border-bottom: none;
            margin-bottom: 0;
        }
        
        .section-title {
            color: #2c3e50;
            font-size: 1.1rem;
            font-weight: 600;
            margin-bottom: 15px;
            display: flex;
            align-items: center;
        }
        
        .section-title i {
            margin-right: 10px;
            color: #007bff;
        }
        
        .required {
            color: #dc3545;
        }
        
        .photographer-info-modal {
            background: linear-gradient(135deg, #f8f9fa 0%, #e9ecef 100%);
            border-radius: 8px;
            padding: 15px;
            margin-bottom: 20px;
            border-left: 4px solid #007bff;
        }

        /* New styles for ratings and reviews */
        .rating-display {
            margin: 10px 0;
        }
        
        .star-rating {
            color: #ffc107;
            font-size: 1.1rem;
            margin-right: 8px;
        }
        
        .rating-text {
            font-size: 0.9rem;
            color: #6c757d;
        }
        
        .review-summary {
            font-size: 0.85rem;
            color: #6c757d;
            margin-top: 5px;
        }
        
        .review-item {
            border-bottom: 1px solid #e9ecef;
            padding: 15px 0;
            margin-bottom: 15px;
        }
        
        .review-item:last-child {
            border-bottom: none;
            margin-bottom: 0;
        }
        
        .review-header {
            display: flex;
            justify-content: space-between;
            align-items: center;
            margin-bottom: 8px;
        }
        
        .reviewer-name {
            font-weight: 600;
            color: #2c3e50;
        }
        
        .review-date {
            font-size: 0.8rem;
            color: #6c757d;
        }
        
        .review-rating {
            color: #ffc107;
            font-size: 0.9rem;
            margin-bottom: 5px;
        }
        
        .review-content {
            font-size: 0.9rem;
            line-height: 1.4;
            color: #495057;
        }
        
        .no-reviews {
            text-align: center;
            color: #6c757d;
            font-style: italic;
            padding: 20px;
        }
        
        .verified-review {
            color: #28a745;
            font-size: 0.8rem;
            margin-left: 5px;
        }

        .reviews-section {
            margin-top: 20px;
            padding-top: 20px;
            border-top: 1px solid #e9ecef;
        }
    </style>
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">
    <!-- Search Header Section -->
    <div>
        <div class="container">
            <div class="row">
                <div class="col-12 text-center">
                    <h1>Find Professional Photographers</h1>
                    <p>Discover verified photographers with reviews</p>
                </div>
            </div>
        </div>
    </div>

    <!-- Search and Filter Section -->
    <div>
        <div class="row">
            <div class="col-md-4 mb-3">
                <label for="txtSearch">Search</label>
                <asp:TextBox ID="txtSearch" runat="server" CssClass="form-control" 
                    placeholder="Search by name or business..." />
            </div>

            <div class="col-md-2 mb-3">
                <asp:Button ID="btnSearch" runat="server" Text="Search" 
                    CssClass="btn btn-primary" OnClick="btnSearch_Click" />
            </div>
        </div>
    </div>

    <!-- Results Count -->
    <div>
        <asp:Label ID="lblResultsCount" runat="server" Text=""></asp:Label>
    </div>

    <!-- Photographers Grid -->
    <div class="row" id="photographersContainer" runat="server">
        <asp:Repeater ID="rptPhotographers" runat="server" OnItemCommand="rptPhotographers_ItemCommand">
            <ItemTemplate>
                <div class="col-lg-4 col-md-6 mb-4">
                    <div class="card h-100">
                        <div class="card-body text-center">
                            <!-- Photographer Name/Business -->
                            <h5 class="card-title">
                                <%# !string.IsNullOrEmpty(Eval("BusinessName").ToString()) ? 
                                    Eval("BusinessName").ToString() : 
                                    Eval("FirstName").ToString() + " " + Eval("LastName").ToString() %>
                            </h5>
                            
                            <!-- Verification Status -->
                            <span class="badge bg-success mb-2">Verified</span>

                            <!-- Rating Display -->
                            <div class="rating-display">
                                <div class="star-rating">
                                    <%# GetStarRating(Convert.ToDecimal(Eval("AverageRating") ?? 0)) %>
                                    <span class="rating-text">
                                        <%# String.Format("({0:F1})", Convert.ToDecimal(Eval("AverageRating") ?? 0)) %>
                                    </span>
                                </div>
                                <div class="review-summary">
                                    <%# Convert.ToInt32(Eval("TotalReviews") ?? 0) %> review(s)
                                </div>
                            </div>
                            
                            <!-- Bio Preview -->
                            <p class="card-text">
                                <%# TruncateText(Eval("Bio") != null ? Eval("Bio").ToString() : "No bio available", 100) %>
                            </p>
                            
                            <asp:Panel ID="pnlPortfolio" runat="server" 
                                Visible='<%# !string.IsNullOrEmpty(Eval("PortfolioURL").ToString()) %>'>
                                <p>
                                    <a href="<%# GetPortfolioUrl(Eval("PortfolioURL").ToString()) %>" target="_blank" rel="noopener noreferrer">View Portfolio</a>
                                </p>
                            </asp:Panel>
                            
                            <!-- Action Buttons -->
                            <div class="d-grid gap-2 mt-auto">
                                <asp:Button ID="btnViewDetails" runat="server" 
                                    Text="View Details & Reviews" 
                                    CssClass="btn btn-primary"
                                    CommandName="ViewDetails"
                                    CommandArgument='<%# Eval("PhotographerID") %>' />
                                <asp:Button ID="btnMessage" runat="server" 
                                    Text="Message" 
                                    CssClass="btn btn-secondary"
                                    CommandName="Message"
                                    CommandArgument='<%# Eval("PhotographerID") %>' />
                            </div>
                        </div>
                    </div>
                </div>
            </ItemTemplate>
        </asp:Repeater>
    </div>

    <!-- No Results Message -->
    <div id="noResultsMessage" runat="server" visible="false">
        <h4>No photographers found</h4>
        <p>Try adjusting your search criteria.</p>
        <asp:Button ID="btnClearFilters" runat="server" Text="Clear Filters" 
            CssClass="btn btn-outline-primary" OnClick="btnClearFilters_Click" />
    </div>

    <!-- Photographer Details Modal -->
    <div class="modal fade" id="photographerModal" tabindex="-1" style="display: none;">
        <div class="modal-dialog modal-lg">
            <div class="modal-content">
                <div class="modal-header">
                    <h5 class="modal-title" id="modalTitle">Photographer Details</h5>
                    <button type="button" class="btn-close" data-bs-dismiss="modal" onclick="closeModal()" aria-label="Close">
                        <span aria-hidden="true">&times;</span>
                    </button>
                </div>
                <div class="modal-body">
                    <div id="modalContent">
                        <!-- Content will be loaded here -->
                    </div>
                    
                    <!-- Reviews Section in Modal -->
                    <div class="reviews-section">
                        <h5>
                            <i class="fas fa-star text-warning"></i> Reviews & Ratings
                        </h5>
                        <div id="reviewsContent">
                            <!-- Reviews will be loaded here -->
                        </div>
                    </div>
                </div>
                <div class="modal-footer">
                    <button type="button" class="btn btn-secondary" onclick="closeModal()">Close</button>
                </div>
            </div>
        </div>
    </div>

    <!-- Booking Request Modal -->
    <div class="modal fade booking-modal" id="bookingModal" tabindex="-1" style="display: none;">
        <div class="modal-dialog modal-lg">
            <div class="modal-content">
                <div class="modal-header">
                    <h5 class="modal-title">
                        <i class="fas fa-calendar-plus"></i> Book Photographer
                    </h5>
                    <button type="button" class="btn-close" onclick="closeBookingModal()" aria-label="Close">
                        <span aria-hidden="true">&times;</span>
                    </button>
                </div>
                <div class="modal-body">
                    <!-- Photographer Info -->
                    <div class="photographer-info-modal">
                        <h6><i class="fas fa-camera"></i> Selected Photographer</h6>
                        <div id="selectedPhotographerInfo"></div>
                    </div>

                    <!-- Booking Form -->
                    <form>
                        <!-- Event Details Section -->
                        <div class="booking-form-section">
                            <h5 class="section-title">
                                <i class="fas fa-info-circle"></i>
                                Event Details <span class="required">*</span>
                            </h5>
                            
                            <div class="row">
                                <div class="col-md-6 mb-3">
                                    <label class="form-label">Event Type <span class="required">*</span></label>
                                    <asp:DropDownList ID="ddlModalEventType" runat="server" CssClass="form-select">
                                        <asp:ListItem Value="" Text="Select Event Type" />
                                        <asp:ListItem Value="Wedding" Text="Wedding" />
                                        <asp:ListItem Value="Portrait" Text="Portrait Session" />
                                        <asp:ListItem Value="Family" Text="Family Photos" />
                                        <asp:ListItem Value="Engagement" Text="Engagement" />
                                        <asp:ListItem Value="Maternity" Text="Maternity" />
                                        <asp:ListItem Value="Birthday" Text="Birthday Party" />
                                        <asp:ListItem Value="Corporate" Text="Corporate Event" />
                                        <asp:ListItem Value="Graduation" Text="Graduation" />
                                        <asp:ListItem Value="Other" Text="Other" />
                                    </asp:DropDownList>
                                </div>
                                
                                <div class="col-md-6 mb-3">
                                    <label class="form-label">Photography Category</label>
                                    <asp:DropDownList ID="ddlModalCategory" runat="server" CssClass="form-select">
                                        <asp:ListItem Value="" Text="Select Category" />
                                    </asp:DropDownList>
                                </div>
                            </div>

                            <div class="mb-3">
                                <label class="form-label">Event Description <span class="required">*</span></label>
                                <asp:TextBox ID="txtModalDescription" runat="server" CssClass="form-control" 
                                    TextMode="MultiLine" Rows="3" 
                                    placeholder="Please describe your event, what type of photos you need, and any specific requirements..."></asp:TextBox>
                            </div>
                        </div>

                        <!-- Date & Time Section -->
                        <div class="booking-form-section">
                            <h5 class="section-title">
                                <i class="fas fa-calendar-alt"></i>
                                Date & Time <span class="required">*</span>
                            </h5>
                            
                            <div class="row">
                                <div class="col-md-4 mb-3">
                                    <label class="form-label">Event Date <span class="required">*</span></label>
                                    <asp:TextBox ID="txtModalEventDate" runat="server" CssClass="form-control" 
                                        TextMode="Date"></asp:TextBox>
                                </div>
                                
                                <div class="col-md-4 mb-3">
                                    <label class="form-label">Start Time</label>
                                    <asp:TextBox ID="txtModalStartTime" runat="server" CssClass="form-control" 
                                        TextMode="Time"></asp:TextBox>
                                </div>
                                
                                <div class="col-md-4 mb-3">
                                    <label class="form-label">Duration (hours)</label>
                                    <asp:TextBox ID="txtModalDuration" runat="server" CssClass="form-control" 
                                        TextMode="Number" step="0.5" min="0.5" max="24" placeholder="e.g. 2.5"></asp:TextBox>
                                </div>
                            </div>
                        </div>

                        <!-- Location Section -->
                        <div class="booking-form-section">
                            <h5 class="section-title">
                                <i class="fas fa-map-marker-alt"></i>
                                Location <span class="required">*</span>
                            </h5>
                            
                            <div class="mb-3">
                                <label class="form-label">Event Location <span class="required">*</span></label>
                                <asp:TextBox ID="txtModalLocation" runat="server" CssClass="form-control" 
                                    placeholder="Enter the full address or location details..."></asp:TextBox>
                            </div>
                        </div>

                        <!-- Budget & Additional Info Section -->
                        <div class="booking-form-section">
                            <h5 class="section-title">
                                <i class="fas fa-dollar-sign"></i>
                                Budget & Additional Info
                            </h5>
                            
                            <div class="row">
                                <div class="col-md-6 mb-3">
                                    <label class="form-label">Your Budget ($)</label>
                                    <asp:TextBox ID="txtModalBudget" runat="server" CssClass="form-control" 
                                        TextMode="Number" step="0.01" min="0" placeholder="Optional"></asp:TextBox>
                                </div>
                            </div>

                            <div class="mb-3">
                                <label class="form-label">Special Requests</label>
                                <asp:TextBox ID="txtModalSpecialRequests" runat="server" CssClass="form-control" 
                                    TextMode="MultiLine" Rows="3" 
                                    placeholder="Any special requests, specific shots you want, equipment needs, etc..."></asp:TextBox>
                            </div>
                        </div>
                    </form>
                </div>
                <div class="modal-footer">
                    <button type="button" class="btn btn-secondary" onclick="closeBookingModal()">Cancel</button>
                    <asp:Button ID="btnSubmitBooking" runat="server" CssClass="btn btn-primary" 
                        Text="Send Booking Request" OnClick="btnSubmitBooking_Click" />
                </div>
            </div>
        </div>
    </div>

    <!-- Hidden fields for booking modal -->
    <asp:HiddenField ID="hdnSelectedPhotographerID" runat="server" />
    <asp:HiddenField ID="hdnSelectedPhotographerUserID" runat="server" />

    <script type="text/javascript">
        // Debug function to check form values before submission
        function debugBookingForm() {
            console.log('=== Booking Form Debug Info ===');
            console.log('Selected Photographer ID:', document.getElementById('<%= hdnSelectedPhotographerID.ClientID %>').value);
            console.log('Selected Photographer User ID:', document.getElementById('<%= hdnSelectedPhotographerUserID.ClientID %>').value);
            console.log('Event Type:', document.getElementById('<%= ddlModalEventType.ClientID %>').value);
            console.log('Category:', document.getElementById('<%= ddlModalCategory.ClientID %>').value);
            console.log('Description:', document.getElementById('<%= txtModalDescription.ClientID %>').value);
            console.log('Event Date:', document.getElementById('<%= txtModalEventDate.ClientID %>').value);
            console.log('Start Time:', document.getElementById('<%= txtModalStartTime.ClientID %>').value);
            console.log('Duration:', document.getElementById('<%= txtModalDuration.ClientID %>').value);
            console.log('Location:', document.getElementById('<%= txtModalLocation.ClientID %>').value);
            console.log('Budget:', document.getElementById('<%= txtModalBudget.ClientID %>').value);
            console.log('Special Requests:', document.getElementById('<%= txtModalSpecialRequests.ClientID %>').value);
            console.log('===============================');
        }

        function showPhotographerModal(details, reviews) {
            document.getElementById('modalContent').innerHTML = details;
            document.getElementById('reviewsContent').innerHTML = reviews;

            // Try Bootstrap first, then fallback to jQuery
            if (typeof bootstrap !== 'undefined') {
                var modal = new bootstrap.Modal(document.getElementById('photographerModal'));
                modal.show();
            } else if (typeof $ !== 'undefined' && $.fn.modal) {
                $('#photographerModal').modal('show');
            } else {
                // Fallback for when neither Bootstrap nor jQuery modal is available
                var modal = document.getElementById('photographerModal');
                modal.style.display = 'block';
                modal.classList.add('show');
                document.body.classList.add('modal-open');

                // Add backdrop
                var backdrop = document.createElement('div');
                backdrop.className = 'modal-backdrop fade show';
                backdrop.onclick = function () { closeModal(); };
                document.body.appendChild(backdrop);
            }
        }

        function closeModal() {
            var modal = document.getElementById('photographerModal');
            modal.style.display = 'none';
            modal.classList.remove('show');
            document.body.classList.remove('modal-open');

            // Remove backdrop
            var backdrop = document.querySelector('.modal-backdrop');
            if (backdrop) {
                backdrop.remove();
            }
        }

        // FIXED: Updated showBookingModal function - this was the main issue
        function showBookingModal(photographerID, photographerUserID, photographerName) {
            console.log('showBookingModal called with:', {
                photographerID: photographerID,
                photographerUserID: photographerUserID,
                photographerName: photographerName
            });

            // Store photographer info in hidden fields
            document.getElementById('<%= hdnSelectedPhotographerID.ClientID %>').value = photographerID;
            document.getElementById('<%= hdnSelectedPhotographerUserID.ClientID %>').value = photographerUserID;
            
            console.log('Hidden fields set to:', {
                photographerID: document.getElementById('<%= hdnSelectedPhotographerID.ClientID %>').value,
                photographerUserID: document.getElementById('<%= hdnSelectedPhotographerUserID.ClientID %>').value
            });

            // Update photographer info in modal
            document.getElementById('selectedPhotographerInfo').innerHTML =
                '<strong>' + photographerName + '</strong><br><small class="text-muted">You are requesting a booking with this photographer</small>';

            // Set minimum date to today
            var today = new Date().toISOString().split('T')[0];
            document.getElementById('<%= txtModalEventDate.ClientID %>').setAttribute('min', today);
            
            // Close any existing modal first
            closeModal();
            
            // Small delay to ensure the previous modal is fully closed
            setTimeout(function() {
                // Show the booking modal
                try {
                    if (typeof bootstrap !== 'undefined') {
                        console.log('Using Bootstrap to show modal');
                        var bookingModalElement = document.getElementById('bookingModal');
                        var modal = new bootstrap.Modal(bookingModalElement, {
                            backdrop: 'static', // Prevent clicking outside to close
                            keyboard: true
                        });
                        modal.show();
                    } else if (typeof $ !== 'undefined' && $.fn.modal) {
                        console.log('Using jQuery to show modal');
                        $('#bookingModal').modal('show');
                    } else {
                        console.log('Using fallback modal display');
                        // Fallback for when neither Bootstrap nor jQuery modal is available
                        var modal = document.getElementById('bookingModal');
                        modal.style.display = 'block';
                        modal.classList.add('show');
                        document.body.classList.add('modal-open');

                        // Remove any existing backdrop first
                        var existingBackdrop = document.querySelector('.modal-backdrop');
                        if (existingBackdrop) {
                            existingBackdrop.remove();
                        }

                        // Add new backdrop
                        var backdrop = document.createElement('div');
                        backdrop.className = 'modal-backdrop fade show';
                        backdrop.onclick = function () { closeBookingModal(); };
                        document.body.appendChild(backdrop);
                    }
                    console.log('Booking modal should now be visible');
                } catch (error) {
                    console.error('Error showing booking modal:', error);
                    alert('Error opening booking form. Please try again.');
                }
            }, 100); // 100ms delay
        }

        function closeBookingModal() {
            console.log('closeBookingModal called');
            try {
                if (typeof bootstrap !== 'undefined') {
                    var bookingModalElement = document.getElementById('bookingModal');
                    var modal = bootstrap.Modal.getInstance(bookingModalElement);
                    if (modal) {
                        modal.hide();
                    }
                } else if (typeof $ !== 'undefined' && $.fn.modal) {
                    $('#bookingModal').modal('hide');
                } else {
                    // Fallback
                    var modal = document.getElementById('bookingModal');
                    modal.style.display = 'none';
                    modal.classList.remove('show');
                    document.body.classList.remove('modal-open');

                    // Remove backdrop
                    var backdrop = document.querySelector('.modal-backdrop');
                    if (backdrop) {
                        backdrop.remove();
                    }
                }
                
                // Clear form
                clearBookingForm();
            } catch (error) {
                console.error('Error closing booking modal:', error);
            }
        }

        function clearBookingForm() {
            try {
                document.getElementById('<%= txtModalDescription.ClientID %>').value = '';
                document.getElementById('<%= txtModalEventDate.ClientID %>').value = '';
                document.getElementById('<%= txtModalStartTime.ClientID %>').value = '';
                document.getElementById('<%= txtModalDuration.ClientID %>').value = '';
                document.getElementById('<%= txtModalLocation.ClientID %>').value = '';
                document.getElementById('<%= txtModalBudget.ClientID %>').value = '';
                document.getElementById('<%= txtModalSpecialRequests.ClientID %>').value = '';
                document.getElementById('<%= ddlModalEventType.ClientID %>').selectedIndex = 0;
                document.getElementById('<%= ddlModalCategory.ClientID %>').selectedIndex = 0;
            } catch (error) {
                console.error('Error clearing booking form:', error);
            }
        }

        // FIXED: Simplified functions
        function startConversation(photographerUserId) {
            console.log('startConversation called with:', photographerUserId);
            __doPostBack('startConversation', photographerUserId);
        }

        // Close modal when clicking close button
        document.addEventListener('DOMContentLoaded', function () {
            console.log('DOM Content Loaded - Setting up event listeners');
            
            var closeButtons = document.querySelectorAll('[data-bs-dismiss="modal"], [data-dismiss="modal"]');
            closeButtons.forEach(function (button) {
                button.addEventListener('click', function () {
                    console.log('Close button clicked');
                    closeModal();
                });
            });
            
            // Add event listener to the submit button to debug before submission
            var submitBtn = document.getElementById('<%= btnSubmitBooking.ClientID %>');
            if (submitBtn) {
                submitBtn.addEventListener('click', function (e) {
                    console.log('Submit booking button clicked!');
                    debugBookingForm();
                });
            }
        });

        // Add some CSS to ensure modals work properly
        window.addEventListener('load', function () {
            // Ensure modal backdrop works
            var style = document.createElement('style');
            style.innerHTML = `
                .modal-backdrop {
                    position: fixed;
                    top: 0;
                    left: 0;
                    z-index: 1040;
                    width: 100vw;
                    height: 100vh;
                    background-color: #000;
                    opacity: 0.5;
                }
                .modal.show {
                    display: block !important;
                    z-index: 1050;
                }
                body.modal-open {
                    overflow: hidden;
                }
            `;
            document.head.appendChild(style);
        });
    </script>
</asp:Content>