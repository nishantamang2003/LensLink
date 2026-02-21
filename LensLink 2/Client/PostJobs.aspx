<%@ Page Title="Post Jobs" Language="C#" MasterPageFile="~/Client/ClientSite.Master" AutoEventWireup="true" CodeBehind="PostJobs.aspx.cs" Inherits="LensLink_2.Client.PostJobs" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <style>
        /* All CSS styles remain exactly the same */
        .post-job-container {
            max-width: 800px;
            margin: 0 auto;
            background: white;
            border-radius: 12px;
            box-shadow: 0 4px 20px rgba(0,0,0,0.08);
            overflow: hidden;
        }
        
        .post-job-header {
            background: linear-gradient(135deg, #007bff 0%, #0056b3 100%);
            color: white;
            padding: 30px;
            text-align: center;
        }
        
        .post-job-header h1 {
            margin: 0;
            font-size: 2rem;
            font-weight: 600;
        }
        
        .post-job-header p {
            margin: 10px 0 0 0;
            opacity: 0.9;
            font-size: 1.1rem;
        }
        
        .form-section {
            padding: 30px;
        }
        
        .section-title {
            font-size: 1.3rem;
            font-weight: 600;
            color: #333;
            margin-bottom: 20px;
            padding-bottom: 10px;
            border-bottom: 2px solid #e9ecef;
            display: flex;
            align-items: center;
        }
        
        .section-title i {
            margin-right: 10px;
            color: #007bff;
        }
        
        .form-group {
            margin-bottom: 25px;
        }
        
        .form-label {
            font-weight: 600;
            color: #333;
            margin-bottom: 8px;
            display: block;
            font-size: 0.95rem;
        }
        
        .required {
            color: #dc3545;
        }
        
        .form-control {
            border: 2px solid #e9ecef;
            border-radius: 8px;
            padding: 12px 15px;
            font-size: 1rem;
            transition: all 0.3s;
            width: 100%;
            box-sizing: border-box;
        }
        
        .form-control:focus {
            border-color: #007bff;
            box-shadow: 0 0 0 0.2rem rgba(0, 123, 255, 0.25);
            outline: none;
        }
        
        .form-select {
            border: 2px solid #e9ecef;
            border-radius: 8px;
            padding: 12px 15px;
            font-size: 1rem;
            transition: all 0.3s;
            width: 100%;
            background-color: white;
            box-sizing: border-box;
            appearance: none;
            background-image: url('data:image/svg+xml;charset=US-ASCII,<svg xmlns="http://www.w3.org/2000/svg" viewBox="0 0 4 5"><path fill="%23666" d="M2 0L0 2h4zm0 5L0 3h4z"/></svg>');
            background-repeat: no-repeat;
            background-position: right 12px center;
            background-size: 12px;
        }
        
        .form-select:focus {
            border-color: #007bff;
            box-shadow: 0 0 0 0.2rem rgba(0, 123, 255, 0.25);
            outline: none;
        }
        
        .textarea-control {
            min-height: 120px;
            resize: vertical;
        }
        
        .row {
            display: flex;
            gap: 20px;
            margin: 0 -10px;
        }
        
        .col-md-6 {
            flex: 1;
            padding: 0 10px;
        }
        
        .budget-info {
            background-color: #f8f9fa;
            padding: 15px;
            border-radius: 8px;
            margin-top: 10px;
        }
        
        .budget-info small {
            color: #6c757d;
            font-size: 0.85rem;
        }
        
        .btn-post-job {
            background: linear-gradient(135deg, #28a745 0%, #20c997 100%);
            border: none;
            color: white;
            padding: 15px 40px;
            font-size: 1.1rem;
            font-weight: 600;
            border-radius: 50px;
            cursor: pointer;
            transition: all 0.3s;
            width: 100%;
            margin-top: 20px;
        }
        
        .btn-post-job:hover {
            background: linear-gradient(135deg, #218838 0%, #1ea085 100%);
            transform: translateY(-2px);
            box-shadow: 0 6px 20px rgba(40, 167, 69, 0.3);
        }
        
        .btn-draft {
            background: #6c757d;
            border: none;
            color: white;
            padding: 12px 30px;
            font-size: 1rem;
            font-weight: 600;
            border-radius: 50px;
            cursor: pointer;
            transition: all 0.3s;
            margin-right: 15px;
        }
        
        .btn-draft:hover {
            background: #545b62;
        }
        
        .form-actions {
            display: flex;
            justify-content: space-between;
            align-items: center;
            margin-top: 30px;
            padding-top: 20px;
            border-top: 1px solid #e9ecef;
        }
        
        .checkbox-group {
            display: flex;
            align-items: center;
            gap: 10px;
            margin-top: 15px;
        }
        
        .checkbox-group input[type="checkbox"] {
            width: 18px;
            height: 18px;
            accent-color: #007bff;
        }
        
        .checkbox-group label {
            font-size: 0.9rem;
            color: #6c757d;
            margin-bottom: 0;
        }
        
        .alert {
            padding: 15px;
            border-radius: 8px;
            margin-bottom: 20px;
        }
        
        .alert-success {
            background-color: #d1f2eb;
            border: 1px solid #a7dcc2;
            color: #155724;
        }
        
        .alert-danger {
            background-color: #f8d7da;
            border: 1px solid #f5c6cb;
            color: #721c24;
        }
        
        .text-danger {
            color: #dc3545;
            font-size: 0.85rem;
            margin-top: 5px;
            display: block;
        }
        
        .optional-section {
            background-color: #f8f9fa;
            border-radius: 8px;
            padding: 20px;
            margin-top: 20px;
            border: 1px solid #e9ecef;
        }
        
        .optional-section .section-title {
            border-bottom: 1px solid #dee2e6;
            margin-bottom: 15px;
            padding-bottom: 8px;
            font-size: 1.1rem;
        }
        
        .field-help {
            font-size: 0.8rem;
            color: #6c757d;
            margin-top: 5px;
            display: block;
        }
        
        .required-fields-note {
            background-color: #fff3cd;
            border: 1px solid #ffeaa7;
            border-radius: 8px;
            padding: 15px;
            margin-bottom: 20px;
            color: #856404;
        }
        
        @media (max-width: 768px) {
            .row {
                flex-direction: column;
                gap: 0;
            }
            
            .col-md-6 {
                padding: 0;
            }
            
            .form-actions {
                flex-direction: column;
                gap: 15px;
            }
            
            .btn-draft {
                width: 100%;
                margin-right: 0;
            }
            
            .post-job-container {
                margin: 10px;
                border-radius: 8px;
            }
            
            .form-section {
                padding: 20px;
            }
        }
    </style>
    <link rel="stylesheet" href="https://cdnjs.cloudflare.com/ajax/libs/font-awesome/6.0.0/css/all.min.css">
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">
    <div class="post-job-container">
        <!-- Header Section -->
        <div class="post-job-header">
            <h1><i class="fas fa-briefcase"></i> Post a Photography Job</h1>
            <p>Connect with talented photographers for your next project</p>
        </div>
        
        <!-- Alert Messages -->
        <asp:Panel ID="pnlMessage" runat="server" Visible="false" CssClass="alert">
            <asp:Label ID="lblMessage" runat="server"></asp:Label>
        </asp:Panel>
        
        <!-- Form Section -->
        <div class="form-section">
            
            <!-- Required Fields Note -->
            <div class="required-fields-note">
                <i class="fas fa-exclamation-triangle"></i>
                <strong>All Fields Required:</strong> Please fill in all the information below to post your photography job.
                This helps photographers understand your needs and provide accurate proposals.
            </div>
            
            <!-- Basic Job Information - REQUIRED -->
            <div class="section-title">
                <i class="fas fa-info-circle"></i>
                Basic Job Information
            </div>
            
            <div class="form-group">
                <label class="form-label">Job Title <span class="required">*</span></label>
                <asp:TextBox ID="txtJobTitle" runat="server" CssClass="form-control" 
                    placeholder="e.g., Wedding Photography - Central Park" MaxLength="150"></asp:TextBox>
                <asp:RequiredFieldValidator ID="rfvJobTitle" runat="server" ControlToValidate="txtJobTitle" 
                    ErrorMessage="Job title is required" CssClass="text-danger" Display="Dynamic"></asp:RequiredFieldValidator>
                <small class="field-help">Make it specific and engaging to attract the right photographers</small>
            </div>
            
            <div class="form-group">
                <label class="form-label">Job Description <span class="required">*</span></label>
                <asp:TextBox ID="txtDescription" runat="server" TextMode="MultiLine" CssClass="form-control textarea-control" 
                    placeholder="Provide a detailed description of what you're looking for. Include the style, mood, specific shots needed, and any special requirements." Rows="6"></asp:TextBox>
                <asp:RequiredFieldValidator ID="rfvDescription" runat="server" ControlToValidate="txtDescription" 
                    ErrorMessage="Job description is required" CssClass="text-danger" Display="Dynamic"></asp:RequiredFieldValidator>
                <small class="field-help">Be detailed about your vision, style preferences, and what you expect</small>
            </div>
            
            <div class="row">
                <div class="col-md-6">
                    <div class="form-group">
                        <label class="form-label">Location <span class="required">*</span></label>
                        <asp:TextBox ID="txtLocation" runat="server" CssClass="form-control" 
                            placeholder="City, State or Full Address" MaxLength="200"></asp:TextBox>
                        <asp:RequiredFieldValidator ID="rfvLocation" runat="server" ControlToValidate="txtLocation" 
                            ErrorMessage="Location is required" CssClass="text-danger" Display="Dynamic"></asp:RequiredFieldValidator>
                        <small class="field-help">Where will the photography take place?</small>
                    </div>
                </div>
                <div class="col-md-6">
                    <div class="form-group">
                        <label class="form-label">Budget (NPR) <span class="required">*</span></label>
                        <asp:TextBox ID="txtBudget" runat="server" CssClass="form-control" TextMode="Number" 
                            placeholder="Enter your budget amount" min="1" step="0.01"></asp:TextBox>
                        <asp:RequiredFieldValidator ID="rfvBudget" runat="server" ControlToValidate="txtBudget" 
                            ErrorMessage="Budget is required" CssClass="text-danger" Display="Dynamic"></asp:RequiredFieldValidator>
                        <asp:RangeValidator ID="rvBudget" runat="server" ControlToValidate="txtBudget" 
                            ErrorMessage="Budget must be greater than 0" CssClass="text-danger" Display="Dynamic"
                            MinimumValue="1" MaximumValue="999999" Type="Double"></asp:RangeValidator>
                        <small class="field-help">Your total budget for this photography project</small>
                    </div>
                </div>
            </div>
            
            <!-- Optional Details Section - NOW REQUIRED -->
            <div class="optional-section">
                <div class="section-title">
                    <i class="fas fa-cog"></i>
                    Additional Details <span class="required">*</span>
                </div>
                
                <div class="form-group">
                    <label class="form-label">Photography Category <span class="required">*</span></label>
                    <asp:DropDownList ID="ddlCategory" runat="server" CssClass="form-select">
                        <asp:ListItem Value="">Select a category</asp:ListItem>
                        <asp:ListItem Value="Wedding">Wedding Photography</asp:ListItem>
                        <asp:ListItem Value="Portrait">Portrait Photography</asp:ListItem>
                        <asp:ListItem Value="Event">Event Photography</asp:ListItem>
                        <asp:ListItem Value="Corporate">Corporate Photography</asp:ListItem>
                        <asp:ListItem Value="Product">Product Photography</asp:ListItem>
                        <asp:ListItem Value="Real Estate">Real Estate Photography</asp:ListItem>
                        <asp:ListItem Value="Fashion">Fashion Photography</asp:ListItem>
                        <asp:ListItem Value="Sports">Sports Photography</asp:ListItem>
                        <asp:ListItem Value="Nature">Nature & Landscape</asp:ListItem>
                        <asp:ListItem Value="Food">Food Photography</asp:ListItem>
                        <asp:ListItem Value="Other">Other</asp:ListItem>
                    </asp:DropDownList>
                    <asp:RequiredFieldValidator ID="rfvCategory" runat="server" ControlToValidate="ddlCategory" 
                        ErrorMessage="Category is required" CssClass="text-danger" Display="Dynamic" InitialValue=""></asp:RequiredFieldValidator>
                    <small class="field-help">Helps photographers know if they're a good fit</small>
                </div>
                
                <div class="row">
                    <div class="col-md-6">
                        <div class="form-group">
                            <label class="form-label">Event/Shoot Date <span class="required">*</span></label>
                            <asp:TextBox ID="txtEventDate" runat="server" TextMode="Date" CssClass="form-control"></asp:TextBox>
                            <asp:RequiredFieldValidator ID="rfvEventDate" runat="server" ControlToValidate="txtEventDate" 
                                ErrorMessage="Event date is required" CssClass="text-danger" Display="Dynamic"></asp:RequiredFieldValidator>
                            <small class="field-help">When do you need the photography done?</small>
                        </div>
                    </div>
                    <div class="col-md-6">
                        <div class="form-group">
                            <label class="form-label">Start Time <span class="required">*</span></label>
                            <asp:TextBox ID="txtStartTime" runat="server" TextMode="Time" CssClass="form-control"></asp:TextBox>
                            <asp:RequiredFieldValidator ID="rfvStartTime" runat="server" ControlToValidate="txtStartTime" 
                                ErrorMessage="Start time is required" CssClass="text-danger" Display="Dynamic"></asp:RequiredFieldValidator>
                            <small class="field-help">What time should the session begin?</small>
                        </div>
                    </div>
                </div>
                
                <div class="row">
                    <div class="col-md-6">
                        <div class="form-group">
                            <label class="form-label">Duration <span class="required">*</span></label>
                            <asp:DropDownList ID="ddlDuration" runat="server" CssClass="form-select">
                                <asp:ListItem Value="">Select duration</asp:ListItem>
                                <asp:ListItem Value="1">1 hour</asp:ListItem>
                                <asp:ListItem Value="2">2 hours</asp:ListItem>
                                <asp:ListItem Value="3">3 hours</asp:ListItem>
                                <asp:ListItem Value="4">4 hours</asp:ListItem>
                                <asp:ListItem Value="6">6 hours</asp:ListItem>
                                <asp:ListItem Value="8">8 hours (full day)</asp:ListItem>
                                <asp:ListItem Value="10">10+ hours</asp:ListItem>
                            </asp:DropDownList>
                            <asp:RequiredFieldValidator ID="rfvDuration" runat="server" ControlToValidate="ddlDuration" 
                                ErrorMessage="Duration is required" CssClass="text-danger" Display="Dynamic" InitialValue=""></asp:RequiredFieldValidator>
                            <small class="field-help">How long do you expect the shoot to last?</small>
                        </div>
                    </div>
                    <div class="col-md-6">
                        <div class="form-group">
                            <label class="form-label">Budget Type <span class="required">*</span></label>
                            <asp:DropDownList ID="ddlBudgetType" runat="server" CssClass="form-select">
                                <asp:ListItem Value="">Select budget type</asp:ListItem>
                                <asp:ListItem Value="Fixed">Fixed Project Budget</asp:ListItem>
                                <asp:ListItem Value="Hourly">Hourly Rate</asp:ListItem>
                                <asp:ListItem Value="Negotiable">Negotiable</asp:ListItem>
                                <asp:ListItem Value="Package">Package Deal</asp:ListItem>
                            </asp:DropDownList>
                            <asp:RequiredFieldValidator ID="rfvBudgetType" runat="server" ControlToValidate="ddlBudgetType" 
                                ErrorMessage="Budget type is required" CssClass="text-danger" Display="Dynamic" InitialValue=""></asp:RequiredFieldValidator>
                            <small class="field-help">How would you like to structure payment?</small>
                        </div>
                    </div>
                </div>
                
                <div class="form-group">
                    <label class="form-label">Special Requirements or Equipment Needed <span class="required">*</span></label>
                    <asp:TextBox ID="txtRequirements" runat="server" TextMode="MultiLine" CssClass="form-control" Rows="3"
                        placeholder="e.g., drone photography, underwater shots, specific editing style, lighting equipment, etc."></asp:TextBox>
                    <asp:RequiredFieldValidator ID="rfvRequirements" runat="server" ControlToValidate="txtRequirements" 
                        ErrorMessage="Requirements field is required" CssClass="text-danger" Display="Dynamic"></asp:RequiredFieldValidator>
                    <small class="field-help">Any special skills, equipment, or experience required?</small>
                </div>
                
                <div class="row">
                    <div class="col-md-6">
                        <div class="form-group">
                            <label class="form-label">Expected Number of Final Photos <span class="required">*</span></label>
                            <asp:DropDownList ID="ddlPhotoCount" runat="server" CssClass="form-select">
                                <asp:ListItem Value="">Select range</asp:ListItem>
                                <asp:ListItem Value="1-10">1-10 photos</asp:ListItem>
                                <asp:ListItem Value="11-25">11-25 photos</asp:ListItem>
                                <asp:ListItem Value="26-50">26-50 photos</asp:ListItem>
                                <asp:ListItem Value="51-100">51-100 photos</asp:ListItem>
                                <asp:ListItem Value="101-200">101-200 photos</asp:ListItem>
                                <asp:ListItem Value="200+">200+ photos</asp:ListItem>
                            </asp:DropDownList>
                            <asp:RequiredFieldValidator ID="rfvPhotoCount" runat="server" ControlToValidate="ddlPhotoCount" 
                                ErrorMessage="Photo count is required" CssClass="text-danger" Display="Dynamic" InitialValue=""></asp:RequiredFieldValidator>
                            <small class="field-help">How many edited photos do you expect to receive?</small>
                        </div>
                    </div>
                    <div class="col-md-6">
                        <div class="form-group">
                            <label class="form-label">Delivery Timeline <span class="required">*</span></label>
                            <asp:DropDownList ID="ddlDeliveryTime" runat="server" CssClass="form-select">
                                <asp:ListItem Value="">Select timeline</asp:ListItem>
                                <asp:ListItem Value="24-hours">Within 24 hours</asp:ListItem>
                                <asp:ListItem Value="3-days">Within 3 days</asp:ListItem>
                                <asp:ListItem Value="1-week">Within 1 week</asp:ListItem>
                                <asp:ListItem Value="2-weeks">Within 2 weeks</asp:ListItem>
                                <asp:ListItem Value="1-month">Within 1 month</asp:ListItem>
                                <asp:ListItem Value="flexible">Flexible timeline</asp:ListItem>
                            </asp:DropDownList>
                            <asp:RequiredFieldValidator ID="rfvDeliveryTime" runat="server" ControlToValidate="ddlDeliveryTime" 
                                ErrorMessage="Delivery timeline is required" CssClass="text-danger" Display="Dynamic" InitialValue=""></asp:RequiredFieldValidator>
                            <small class="field-help">When do you need the final photos delivered?</small>
                        </div>
                    </div>
                </div>
            </div>
            
            <!-- Contact and Communication - NO ASTERISKS HERE -->
            <div class="section-title">
                <i class="fas fa-envelope"></i>
                Contact & Communication
            </div>
            
            <div class="form-group">
                <label class="form-label">Preferred Contact Method</label>
                <asp:DropDownList ID="ddlContactMethod" runat="server" CssClass="form-select">
                    <asp:ListItem Value="Platform">Through LensLink Platform (Recommended)</asp:ListItem>
                    <asp:ListItem Value="Email">Email</asp:ListItem>
                    <asp:ListItem Value="Phone">Phone Call</asp:ListItem>
                    <asp:ListItem Value="Text">Text Message</asp:ListItem>
                </asp:DropDownList>
                <small class="field-help">How would you like photographers to contact you?</small>
            </div>
            
            <div class="form-group">
                <label class="form-label">Additional Notes</label>
                <asp:TextBox ID="txtAdditionalNotes" runat="server" TextMode="MultiLine" CssClass="form-control" Rows="3"
                    placeholder="Any other information photographers should know about this project? Timeline flexibility, style preferences, etc."></asp:TextBox>
                <small class="field-help">Share any other important details about your project</small>
            </div>
            
            <div class="budget-info">
                <small>
                    <i class="fas fa-info-circle"></i>
                    <strong>Pricing Tip:</strong> Providing a realistic budget helps photographers understand your expectations and submit appropriate proposals. 
                    Consider factors like location, duration, number of photos, and level of editing required.
                </small>
            </div>
            
            <!-- Terms and Actions -->
            <div class="checkbox-group">
                <asp:CheckBox ID="chkTerms" runat="server" />
                <label for="<%= chkTerms.ClientID %>">
                    I agree to the <a href="#" target="_blank">Terms of Service</a> and confirm that all information provided is accurate. <span class="required">*</span>
                </label>
            </div>
            
            <div class="form-actions">
                <div>
                    <asp:Button ID="btnSaveDraft" runat="server" Text="Save as Draft" CssClass="btn-draft" 
                        OnClick="btnSaveDraft_Click" CausesValidation="false" />
                </div>
                <asp:Button ID="btnPostJob" runat="server" Text="Post Job Now" CssClass="btn-post-job" 
                    OnClick="btnPostJob_Click" />
            </div>
        </div>
    </div>
</asp:Content>