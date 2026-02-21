<%@ Page Title="Browse Jobs - LensLink" Language="C#" MasterPageFile="~/Client/ClientSite.Master" AutoEventWireup="true" CodeBehind="ViewJobs.aspx.cs" Inherits="LensLink_2.Client.ViewJobs" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <style>
        /* Custom styles for professional job listing */
        .job-search-container {
            background: linear-gradient(135deg, #667eea 0%, #764ba2 100%);
            padding: 60px 0;
            margin-bottom: 40px;
        }
        
        .search-card {
            background: white;
            border-radius: 15px;
            padding: 30px;
            box-shadow: 0 10px 30px rgba(0,0,0,0.1);
        }
        
        .job-card {
            background: white;
            border-radius: 12px;
            padding: 25px;
            margin-bottom: 20px;
            box-shadow: 0 4px 15px rgba(0,0,0,0.08);
            transition: all 0.3s ease;
            border-left: 4px solid #667eea;
        }
        
        .job-card:hover {
            transform: translateY(-5px);
            box-shadow: 0 8px 25px rgba(0,0,0,0.15);
        }
        
        .company-logo {
            width: 60px;
            height: 60px;
            border-radius: 8px;
            object-fit: cover;
            margin-right: 20px;
        }
        
        .job-title {
            font-size: 1.4rem;
            font-weight: 600;
            color: #2d3748;
            margin-bottom: 8px;
        }
        
        .company-name {
            color: #667eea;
            font-weight: 500;
            font-size: 1.1rem;
            margin-bottom: 10px;
        }
        
        .job-meta {
            display: flex;
            flex-wrap: wrap;
            gap: 15px;
            margin: 15px 0;
        }
        
        .meta-item {
            display: flex;
            align-items: center;
            color: #718096;
            font-size: 0.95rem;
        }
        
        .meta-item i {
            margin-right: 6px;
            color: #667eea;
        }
        
        .job-type-badge {
            background: #e6fffa;
            color: #319795;
            padding: 4px 12px;
            border-radius: 20px;
            font-size: 0.85rem;
            font-weight: 500;
        }
        
        .salary-range {
            color: #38a169;
            font-weight: 600;
        }
        
        .job-description {
            color: #4a5568;
            line-height: 1.6;
            margin: 15px 0;
        }
        
        .btn-apply {
            background: linear-gradient(135deg, #667eea 0%, #764ba2 100%);
            border: none;
            padding: 10px 25px;
            border-radius: 25px;
            color: white;
            font-weight: 500;
            transition: all 0.3s ease;
        }
        
        .btn-apply:hover {
            transform: translateY(-2px);
            box-shadow: 0 4px 15px rgba(102,126,234,0.4);
            color: white;
        }
        
        .btn-view-details {
            background: transparent;
            border: 2px solid #667eea;
            color: #667eea;
            padding: 8px 20px;
            border-radius: 25px;
            font-weight: 500;
            margin-right: 10px;
            transition: all 0.3s ease;
        }
        
        .btn-view-details:hover {
            background: #667eea;
            color: white;
        }
        
        /* New style for View Applications button */
        .btn-view-applications {
            background: transparent;
            border: 2px solid #38a169;
            color: #38a169;
            padding: 8px 20px;
            border-radius: 25px;
            font-weight: 500;
            margin-right: 10px;
            margin-bottom: 8px;
            transition: all 0.3s ease;
        }
        
        .btn-view-applications:hover {
            background: #38a169;
            color: white;
        }
        
        .search-header {
            text-align: center;
            color: white;
            margin-bottom: 30px;
        }
        
        .search-header h1 {
            font-size: 2.5rem;
            margin-bottom: 10px;
        }
        
        .search-header p {
            font-size: 1.2rem;
            opacity: 0.9;
        }
        
        .form-control:focus {
            border-color: #667eea;
            box-shadow: 0 0 0 0.2rem rgba(102,126,234,0.25);
        }
        
        .job-count {
            color: #718096;
            font-size: 1.1rem;
            margin-bottom: 20px;
        }
        
        .no-jobs {
            text-align: center;
            padding: 60px 20px;
            color: #718096;
        }
        
        .no-jobs i {
            font-size: 4rem;
            margin-bottom: 20px;
            color: #e2e8f0;
        }
        
        /* Modal Styles */
        .modal-content {
            border: none;
            border-radius: 15px;
            box-shadow: 0 10px 40px rgba(0,0,0,0.2);
        }
        
        .modal-header {
            border-bottom: 1px solid #e9ecef;
            border-radius: 15px 15px 0 0;
        }
        
        .modal-footer {
            border-top: 1px solid #e9ecef;
            border-radius: 0 0 15px 15px;
        }
        
        .btn-danger {
            background-color: #dc3545;
            border-color: #dc3545;
        }
        
        .btn-danger:hover {
            background-color: #c82333;
            border-color: #bd2130;
        }
        
        .form-label {
            color: #2d3748;
            margin-bottom: 8px;
        }
        
        .modal-body .form-control:focus {
            border-color: #667eea;
            box-shadow: 0 0 0 0.2rem rgba(102,126,234,0.25);
        }
        
        /* View Details Modal Styles */
        .job-details-container {
            padding: 10px;
        }
        
        .job-title-detail {
            font-size: 1.8rem;
            font-weight: 700;
            color: #2d3748;
            margin-bottom: 10px;
        }
        
        .company-name-detail {
            font-size: 1.2rem;
            color: #667eea;
            font-weight: 600;
            margin-bottom: 15px;
        }
        
        .job-id-badge {
            background: #e6fffa;
            color: #319795;
            padding: 6px 12px;
            border-radius: 20px;
            font-size: 0.9rem;
            font-weight: 600;
            margin-bottom: 8px;
            display: inline-block;
        }
        
        .date-posted {
            font-size: 0.9rem;
        }
        
        .detail-item {
            margin-bottom: 20px;
            padding: 15px;
            background: #f8f9fa;
            border-radius: 8px;
            border-left: 4px solid #667eea;
        }
        
        .detail-label {
            font-weight: 600;
            color: #4a5568;
            font-size: 0.95rem;
            margin-bottom: 8px;
            display: block;
        }
        
        .detail-value {
            font-size: 1.1rem;
            color: #2d3748;
            line-height: 1.6;
        }
        
        .budget-amount {
            font-size: 1.3rem;
            font-weight: 700;
            color: #38a169;
        }
        
        .description-box {
            background: white;
            padding: 15px;
            border-radius: 6px;
            border: 1px solid #e2e8f0;
            min-height: 100px;
            white-space: pre-line;
        }
        
        /* Application Card Styles */
        .application-card {
            background: #f8f9fa;
            border-radius: 8px;
            padding: 20px;
            margin-bottom: 15px;
            border-left: 4px solid #38a169;
            transition: all 0.3s ease;
        }
        
        .application-card:hover {
            box-shadow: 0 4px 15px rgba(0,0,0,0.1);
        }
        
        .photographer-name {
            font-size: 1.2rem;
            font-weight: 600;
            color: #2d3748;
            margin-bottom: 8px;
        }
        
        .application-date {
            color: #718096;
            font-size: 0.9rem;
            margin-bottom: 10px;
        }
        
        .application-message {
            color: #4a5568;
            line-height: 1.5;
            background: white;
            padding: 12px;
            border-radius: 4px;
            border: 1px solid #e2e8f0;
        }
        
        .no-applications {
            text-align: center;
            padding: 40px 20px;
            color: #718096;
        }
        
        .no-applications i {
            font-size: 3rem;
            margin-bottom: 15px;
            color: #e2e8f0;
        }
        
        @media (max-width: 768px) {
            .job-card {
                padding: 20px;
            }
            
            .job-meta {
                flex-direction: column;
                gap: 8px;
            }
            
            .search-card {
                padding: 20px;
            }
            
            .search-header h1 {
                font-size: 2rem;
            }
        }
    </style>
    
    <!-- Font Awesome for icons -->
    <link rel="stylesheet" href="https://cdnjs.cloudflare.com/ajax/libs/font-awesome/6.0.0/css/all.min.css">
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">
    <!-- Job Search Header Section -->
    <div class="job-search-container">
        <div class="container">
            <div class="search-header">
                <h1><i class="fas fa-briefcase"></i> Find Your Dream Job</h1>
                <p>Discover amazing opportunities with top companies</p>
            </div>
            
            <div class="search-card">
                <div class="row">
                    <div class="col-md-3 mb-3">
                        <label class="form-label fw-bold">Search Jobs</label>
                        <asp:TextBox ID="TextBoxSearch" runat="server" CssClass="form-control" placeholder="Job title, keywords..."></asp:TextBox>
                    </div>
                    <div class="col-md-2 mb-3">
                        <label class="form-label fw-bold">Category</label>
                        <asp:DropDownList ID="DropDownCategory" runat="server" CssClass="form-select">
                        </asp:DropDownList>
                    </div>
                    <div class="col-md-2 mb-3">
                        <label class="form-label fw-bold">Job Type</label>
                        <asp:DropDownList ID="DropDownJobType" runat="server" CssClass="form-select">
                        </asp:DropDownList>
                    </div>
                    <div class="col-md-3 mb-3">
                        <label class="form-label fw-bold">Location</label>
                        <asp:TextBox ID="TextBoxLocation" runat="server" CssClass="form-control" placeholder="City, state..."></asp:TextBox>
                    </div>
                    <div class="col-md-2 mb-3 d-flex align-items-end gap-2">
                        <asp:Button ID="ButtonSearch" runat="server" Text="Search" CssClass="btn btn-apply flex-fill" OnClick="ButtonSearch_Click" />
                        <asp:Button ID="ButtonClear" runat="server" Text="Clear" CssClass="btn btn-outline-secondary" OnClick="ButtonClear_Click" />
                    </div>
                </div>
            </div>
        </div>
    </div>
    
    <!-- Job Listings Section -->
    <div class="container">
        <!-- Alert Messages -->
        <asp:Label ID="LabelMessage" runat="server" CssClass="alert" Visible="false"></asp:Label>
        
        <!-- Job Count -->
        <div class="d-flex justify-content-between align-items-center mb-4">
            <asp:Label ID="LabelJobCount" runat="server" CssClass="job-count"></asp:Label>
            <div class="d-flex align-items-center">
                <span class="text-muted me-2">Sort by:</span>
                <select class="form-select form-select-sm" style="width: auto;">
                    <option>Most Recent</option>
                    <option>Budget (High to Low)</option>
                    <option>Company A-Z</option>
                </select>
            </div>
        </div>
        
        <!-- Job Cards -->
        <asp:Repeater ID="RepeaterJobs" runat="server" OnItemCommand="RepeaterJobs_ItemCommand">
            <ItemTemplate>
                <div class="job-card">
                    <div class="row">
                        <div class="col-md-8">
                            <div class="d-flex">
                                <img src='<%# ResolveUrl("~/Images/default-company.png") %>' alt="Company Logo" class="company-logo" />
                                <div class="flex-grow-1">
                                    <h3 class="job-title"><%# Eval("Title") %></h3>
                                    <div class="company-name">
                                        <i class="fas fa-building"></i> 
                                        <%# String.IsNullOrEmpty(Eval("CompanyName")?.ToString()) ? "Company Name" : Eval("CompanyName") %>
                                    </div>
                                    
                                    <div class="job-meta">
                                        <div class="meta-item">
                                            <i class="fas fa-map-marker-alt"></i>
                                            <span><%# Eval("Location") %></span>
                                        </div>
                                        <div class="meta-item">
                                            <span class="job-type-badge"><%# Eval("JobType") %></span>
                                        </div>
                                        <div class="meta-item salary-range">
                                            <i class="fas fa-dollar-sign"></i>
                                            <span><%# FormatSalary(Eval("Salary")) %></span>
                                        </div>
                                        <div class="meta-item">
                                            <i class="fas fa-clock"></i>
                                            <span><%# GetTimeAgo(Eval("DatePosted")) %></span>
                                        </div>
                                    </div>
                                    
                                    <p class="job-description">
                                        <%# Eval("Description") != null && Eval("Description").ToString().Length > 150 ? 
                                            Eval("Description").ToString().Substring(0, 150) + "..." : 
                                            Eval("Description") %>
                                    </p>
                                </div>
                            </div>
                        </div>
                        
                        <div class="col-md-4 text-end d-flex flex-column justify-content-between">
                            <div class="mb-3">
                                <small class="text-muted">
                                    <i class="fas fa-eye"></i> Job ID: <%# Eval("JobID") %>
                                </small>
                            </div>
                            
                            <div>
                                <asp:Button ID="ButtonViewDetails" runat="server" 
                                    Text="View Details" 
                                    CssClass="btn btn-view-details"
                                    CommandName="ViewDetails" 
                                    CommandArgument='<%# Eval("JobID") %>' />
                                    
                                <asp:Button ID="ButtonViewApplications" runat="server" 
                                    Text="View Applications" 
                                    CssClass="btn btn-view-applications"
                                    CommandName="ViewApplications" 
                                    CommandArgument='<%# Eval("JobID") %>' />
                                    
                                <asp:Button ID="ButtonEdit" runat="server" 
                                    Text="Edit Job" 
                                    CssClass="btn btn-apply"
                                    CommandName="EditJob" 
                                    CommandArgument='<%# Eval("JobID") %>' />
                            </div>
                        </div>
                    </div>
                </div>
            </ItemTemplate>
            
            <FooterTemplate>
                <asp:PlaceHolder ID="PlaceHolderNoData" runat="server" Visible='<%# ((Repeater)Container.NamingContainer).Items.Count == 0 %>'>
                    <div class="no-jobs">
                        <i class="fas fa-search"></i>
                        <h3>No jobs found</h3>
                        <p>Try adjusting your search criteria or browse all available positions.</p>
                        <asp:Button ID="ButtonBrowseAll" runat="server" Text="Browse All Jobs" CssClass="btn btn-apply" OnClick="ButtonClear_Click" />
                    </div>
                </asp:PlaceHolder>
            </FooterTemplate>
        </asp:Repeater>
        
        <!-- Pagination (if needed) -->
        <div class="d-flex justify-content-center mt-5">
            <nav>
                <ul class="pagination">
                    <li class="page-item disabled">
                        <span class="page-link">Previous</span>
                    </li>
                    <li class="page-item active">
                        <span class="page-link">1</span>
                    </li>
                    <li class="page-item">
                        <a class="page-link" href="#">2</a>
                    </li>
                    <li class="page-item">
                        <a class="page-link" href="#">3</a>
                    </li>
                    <li class="page-item">
                        <a class="page-link" href="#">Next</a>
                    </li>
                </ul>
            </nav>
        </div>
    </div>
    
    <!-- View Job Details Modal -->
    <div class="modal fade" id="viewJobModal" tabindex="-1" aria-labelledby="viewJobModalLabel" aria-hidden="true">
        <div class="modal-dialog modal-lg">
            <div class="modal-content">
                <div class="modal-header" style="background: linear-gradient(135deg, #28a745 0%, #20c997 100%); color: white;">
                    <h5 class="modal-title" id="viewJobModalLabel">
                        <i class="fas fa-eye"></i> Job Details
                    </h5>
                    <button type="button" class="btn-close btn-close-white" data-bs-dismiss="modal" aria-label="Close"></button>
                </div>
                <div class="modal-body">
                    <div class="job-details-container">
                        <div class="row mb-4">
                            <div class="col-md-8">
                                <h3 class="job-title-detail">
                                    <asp:Label ID="LabelViewTitle" runat="server"></asp:Label>
                                </h3>
                                <div class="company-name-detail">
                                    <i class="fas fa-building"></i> 
                                    <asp:Label ID="LabelViewCompany" runat="server"></asp:Label>
                                </div>
                            </div>
                            <div class="col-md-4 text-end">
                                <div class="job-id-badge">
                                    Job ID: <asp:Label ID="LabelViewJobID" runat="server"></asp:Label>
                                </div>
                                <div class="date-posted text-muted">
                                    <i class="fas fa-calendar-alt"></i> 
                                    Posted: <asp:Label ID="LabelViewDatePosted" runat="server"></asp:Label>
                                </div>
                            </div>
                        </div>
                        
                        <div class="row mb-3">
                            <div class="col-md-6">
                                <div class="detail-item">
                                    <label class="detail-label">
                                        <i class="fas fa-map-marker-alt text-primary"></i> Location
                                    </label>
                                    <div class="detail-value">
                                        <asp:Label ID="LabelViewLocation" runat="server"></asp:Label>
                                    </div>
                                </div>
                            </div>
                            <div class="col-md-6">
                                <div class="detail-item">
                                    <label class="detail-label">
                                        <i class="fas fa-dollar-sign text-success"></i> Budget
                                    </label>
                                    <div class="detail-value budget-amount">
                                        <asp:Label ID="LabelViewBudget" runat="server"></asp:Label>
                                    </div>
                                </div>
                            </div>
                        </div>
                        
                        <div class="row mb-3">
                            <div class="col-md-12">
                                <div class="detail-item">
                                    <label class="detail-label">
                                        <i class="fas fa-file-alt text-info"></i> Job Description
                                    </label>
                                    <div class="detail-value description-box">
                                        <asp:Label ID="LabelViewDescription" runat="server"></asp:Label>
                                    </div>
                                </div>
                            </div>
                        </div>
                        
                        <div class="row">
                            <div class="col-md-6">
                                <div class="detail-item">
                                    <label class="detail-label">
                                        <i class="fas fa-user text-secondary"></i> Posted By
                                    </label>
                                    <div class="detail-value">
                                        <asp:Label ID="LabelViewPostedBy" runat="server"></asp:Label>
                                    </div>
                                </div>
                            </div>
                            <div class="col-md-6">
                                <div class="detail-item">
                                    <label class="detail-label">
                                        <i class="fas fa-briefcase text-warning"></i> Job Type
                                    </label>
                                    <div class="detail-value">
                                        <span class="job-type-badge">Full-time</span>
                                    </div>
                                </div>
                            </div>
                        </div>
                    </div>
                </div>
                <div class="modal-footer">
                    <button type="button" class="btn btn-secondary" data-bs-dismiss="modal">
                        <i class="fas fa-times"></i> Close
                    </button>
                    <asp:Button ID="ButtonEditFromView" runat="server" 
                        Text="Edit This Job" 
                        CssClass="btn btn-apply" 
                        OnClick="ButtonEditFromView_Click" />
                </div>
            </div>
        </div>
    </div>

    <!-- View Applications Modal -->
    <div class="modal fade" id="viewApplicationsModal" tabindex="-1" aria-labelledby="viewApplicationsModalLabel" aria-hidden="true">
        <div class="modal-dialog modal-xl">
            <div class="modal-content">
                <div class="modal-header" style="background: linear-gradient(135deg, #38a169 0%, #48bb78 100%); color: white;">
                    <h5 class="modal-title" id="viewApplicationsModalLabel">
                        <i class="fas fa-users"></i> Job Applications
                    </h5>
                    <button type="button" class="btn-close btn-close-white" data-bs-dismiss="modal" aria-label="Close"></button>
                </div>
                <div class="modal-body">
                    <div class="mb-3">
                        <h6 class="text-muted">
                            Job: <strong><asp:Label ID="LabelApplicationJobTitle" runat="server"></asp:Label></strong> 
                            (ID: <asp:Label ID="LabelApplicationJobID" runat="server"></asp:Label>)
                        </h6>
                        <hr />
                    </div>
                    
                    <!-- Applications Repeater -->
                    <asp:Repeater ID="RepeaterApplications" runat="server">
                        <ItemTemplate>
                            <div class="application-card">
                                <div class="row">
                                    <div class="col-md-8">
                                        <div class="photographer-name">
                                            <i class="fas fa-camera"></i> <%# Eval("PhotographerName") %>
                                        </div>
                                        <div class="application-date">
                                            <i class="fas fa-calendar"></i> Applied on: <%# Convert.ToDateTime(Eval("ApplicationDate")).ToString("MMM dd, yyyy") %>
                                        </div>
                                        <div class="application-message">
                                            <strong>Message:</strong><br />
                                            <%# Eval("Message") %>
                                        </div>
                                    </div>
                                    <div class="col-md-4 text-end">
                                        <div class="mb-2">
                                            <span class="badge bg-info">Application ID: <%# Eval("ApplicationID") %></span>
                                        </div>
                                        <div class="mb-2">
                                            <span class="badge bg-secondary">Photographer ID: <%# Eval("PhotographerID") %></span>
                                        </div>
                                        <button type="button" class="btn btn-sm btn-outline-primary">
                                            <i class="fas fa-user"></i> View Profile
                                        </button>
                                    </div>
                                </div>
                            </div>
                        </ItemTemplate>
                        <FooterTemplate>
                            <asp:PlaceHolder ID="PlaceHolderNoApplications" runat="server" Visible='<%# ((Repeater)Container.NamingContainer).Items.Count == 0 %>'>
                                <div class="no-applications">
                                    <i class="fas fa-inbox"></i>
                                    <h5>No Applications Yet</h5>
                                    <p>No photographers have applied for this job yet. Applications will appear here once photographers start applying.</p>
                                </div>
                            </asp:PlaceHolder>
                        </FooterTemplate>
                    </asp:Repeater>
                </div>
                <div class="modal-footer">
                    <button type="button" class="btn btn-secondary" data-bs-dismiss="modal">
                        <i class="fas fa-times"></i> Close
                    </button>
                    <div class="text-muted">
                        Total Applications: <asp:Label ID="LabelApplicationsCount" runat="server" Text="0"></asp:Label>
                    </div>
                </div>
            </div>
        </div>
    </div>

    <!-- Edit Job Modal -->
    <div class="modal fade" id="editJobModal" tabindex="-1" aria-labelledby="editJobModalLabel" aria-hidden="true">
        <div class="modal-dialog modal-lg">
            <div class="modal-content">
                <div class="modal-header" style="background: linear-gradient(135deg, #667eea 0%, #764ba2 100%); color: white;">
                    <h5 class="modal-title" id="editJobModalLabel">
                        <i class="fas fa-edit"></i> Edit Job Details
                    </h5>
                    <button type="button" class="btn-close btn-close-white" data-bs-dismiss="modal" aria-label="Close"></button>
                </div>
                <div class="modal-body">
                    <asp:HiddenField ID="HiddenJobID" runat="server" />
                    
                    <div class="row">
                        <div class="col-md-12 mb-3">
                            <label class="form-label fw-bold">Job Title <span class="text-danger">*</span></label>
                            <asp:TextBox ID="TextBoxEditTitle" runat="server" CssClass="form-control" placeholder="Enter job title"></asp:TextBox>
                            <asp:RequiredFieldValidator ID="RequiredFieldValidatorTitle" runat="server" 
                                ControlToValidate="TextBoxEditTitle" 
                                ErrorMessage="Job title is required" 
                                CssClass="text-danger small" 
                                ValidationGroup="EditJob"></asp:RequiredFieldValidator>
                        </div>
                    </div>
                    
                    <div class="row">
                        <div class="col-md-6 mb-3">
                            <label class="form-label fw-bold">Location <span class="text-danger">*</span></label>
                            <asp:TextBox ID="TextBoxEditLocation" runat="server" CssClass="form-control" placeholder="Enter job location"></asp:TextBox>
                            <asp:RequiredFieldValidator ID="RequiredFieldValidatorLocation" runat="server" 
                                ControlToValidate="TextBoxEditLocation" 
                                ErrorMessage="Location is required" 
                                CssClass="text-danger small" 
                                ValidationGroup="EditJob"></asp:RequiredFieldValidator>
                        </div>
                        <div class="col-md-6 mb-3">
                            <label class="form-label fw-bold">Budget <span class="text-danger">*</span></label>
                            <asp:TextBox ID="TextBoxEditBudget" runat="server" CssClass="form-control" placeholder="Enter budget amount" TextMode="Number"></asp:TextBox>
                            <asp:RequiredFieldValidator ID="RequiredFieldValidatorBudget" runat="server" 
                                ControlToValidate="TextBoxEditBudget" 
                                ErrorMessage="Budget is required" 
                                CssClass="text-danger small" 
                                ValidationGroup="EditJob"></asp:RequiredFieldValidator>
                        </div>
                    </div>
                    
                    <div class="row">
                        <div class="col-md-12 mb-3">
                            <label class="form-label fw-bold">Job Description <span class="text-danger">*</span></label>
                            <asp:TextBox ID="TextBoxEditDescription" runat="server" CssClass="form-control" 
                                TextMode="MultiLine" Rows="5" placeholder="Enter job description"></asp:TextBox>
                            <asp:RequiredFieldValidator ID="RequiredFieldValidatorDescription" runat="server" 
                                ControlToValidate="TextBoxEditDescription" 
                                ErrorMessage="Job description is required" 
                                CssClass="text-danger small" 
                                ValidationGroup="EditJob"></asp:RequiredFieldValidator>
                        </div>
                    </div>
                    
                    <div class="row">
                        <div class="col-md-12 mb-3">
                            <label class="form-label fw-bold">Posted By</label>
                            <asp:TextBox ID="TextBoxEditPostedBy" runat="server" CssClass="form-control" placeholder="Company/Individual name"></asp:TextBox>
                        </div>
                    </div>
                </div>
                <div class="modal-footer">
                    <button type="button" class="btn btn-secondary" data-bs-dismiss="modal">
                        <i class="fas fa-times"></i> Cancel
                    </button>
                    <asp:Button ID="ButtonSaveChanges" runat="server" 
                        Text="Save Changes" 
                        CssClass="btn btn-apply" 
                        OnClick="ButtonSaveChanges_Click"
                        ValidationGroup="EditJob" />
                    <asp:Button ID="ButtonDeleteJob" runat="server" 
                        Text="Delete Job" 
                        CssClass="btn btn-danger ms-2" 
                        OnClick="ButtonDeleteJob_Click"
                        OnClientClick="return confirm('Are you sure you want to delete this job? This action cannot be undone.');" />
                </div>
            </div>
        </div>
    </div>
    
    <!-- Bootstrap JS for Modal -->
    <script src="https://cdnjs.cloudflare.com/ajax/libs/bootstrap/5.1.3/js/bootstrap.bundle.min.js"></script>
</asp:Content>