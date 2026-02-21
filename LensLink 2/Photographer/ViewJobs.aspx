<%@ Page Title="View Jobs" Language="C#" MasterPageFile="~/Photographer/PhotographerSite.Master" AutoEventWireup="true" CodeBehind="ViewJobs.aspx.cs" Inherits="LensLink_2.Photographer.ViewJobs" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <!-- Bootstrap CSS (if not already included) -->
    <link href="https://cdn.jsdelivr.net/npm/bootstrap@5.1.3/dist/css/bootstrap.min.css" rel="stylesheet">
    
    <style>
        .page-header {
            background: linear-gradient(135deg, #667eea 0%, #764ba2 100%);
            color: white;
            padding: 40px 0;
            margin: -30px -30px 30px -30px;
            border-radius: 0 0 15px 15px;
        }

        .page-title {
            font-size: 2.5rem;
            font-weight: 700;
            margin-bottom: 10px;
            text-shadow: 0 2px 4px rgba(0,0,0,0.3);
        }

        .page-subtitle {
            font-size: 1.1rem;
            opacity: 0.9;
            margin-bottom: 0;
        }

        .filters-section {
            background: white;
            border-radius: 15px;
            padding: 25px;
            box-shadow: 0 5px 15px rgba(0,0,0,0.08);
            margin-bottom: 30px;
            border: 1px solid #e9ecef;
        }

        .filters-title {
            font-size: 1.2rem;
            font-weight: 600;
            color: #2c3e50;
            margin-bottom: 20px;
            display: flex;
            align-items: center;
        }

        .filters-title i {
            margin-right: 10px;
            color: #667eea;
        }

        .filter-group {
            margin-bottom: 15px;
        }

        .filter-label {
            font-weight: 500;
            color: #495057;
            margin-bottom: 8px;
            font-size: 0.9rem;
        }

        .form-control, .form-select {
            border: 2px solid #e9ecef;
            border-radius: 8px;
            padding: 10px 15px;
            transition: all 0.3s ease;
            font-size: 0.95rem;
        }

        .form-control:focus, .form-select:focus {
            border-color: #667eea;
            box-shadow: 0 0 0 3px rgba(102, 126, 234, 0.1);
        }

        .btn-search {
            background: linear-gradient(135deg, #667eea 0%, #764ba2 100%);
            border: none;
            color: white;
            padding: 10px 25px;
            border-radius: 8px;
            font-weight: 500;
            transition: all 0.3s ease;
        }

        .btn-search:hover {
            transform: translateY(-2px);
            box-shadow: 0 5px 15px rgba(102, 126, 234, 0.3);
            color: white;
        }

        .btn-clear {
            background: transparent;
            border: 2px solid #6c757d;
            color: #6c757d;
            padding: 8px 20px;
            border-radius: 8px;
            font-weight: 500;
            transition: all 0.3s ease;
        }

        .btn-clear:hover {
            background: #6c757d;
            color: white;
        }

        .jobs-section {
            margin-bottom: 30px;
        }

        .section-header {
            display: flex;
            justify-content: space-between;
            align-items: center;
            margin-bottom: 25px;
        }

        .jobs-count {
            font-size: 1.1rem;
            color: #6c757d;
            font-weight: 500;
        }

        .sort-controls {
            display: flex;
            align-items: center;
            gap: 15px;
        }

        .sort-label {
            font-weight: 500;
            color: #495057;
            font-size: 0.9rem;
        }

        .job-card {
            background: white;
            border-radius: 15px;
            padding: 25px;
            margin-bottom: 20px;
            box-shadow: 0 3px 12px rgba(0,0,0,0.08);
            border: 1px solid #e9ecef;
            transition: all 0.3s ease;
            position: relative;
            overflow: hidden;
        }

        .job-card:hover {
            transform: translateY(-3px);
            box-shadow: 0 8px 25px rgba(0,0,0,0.12);
            border-color: #667eea;
        }

        .job-card::before {
            content: '';
            position: absolute;
            top: 0;
            left: 0;
            width: 100%;
            height: 4px;
            background: linear-gradient(135deg, #667eea 0%, #764ba2 100%);
        }

        .job-header {
            display: flex;
            justify-content: space-between;
            align-items: flex-start;
            margin-bottom: 15px;
        }

        .job-title {
            font-size: 1.4rem;
            font-weight: 700;
            color: #2c3e50;
            margin-bottom: 5px;
            line-height: 1.3;
        }

        .job-client {
            color: #667eea;
            font-weight: 500;
            font-size: 1rem;
            display: flex;
            align-items: center;
        }

        .job-client i {
            margin-right: 6px;
        }

        .job-budget {
            text-align: right;
        }

        .budget-amount {
            font-size: 1.5rem;
            font-weight: 700;
            color: #27ae60;
            line-height: 1;
        }

        .budget-label {
            font-size: 0.85rem;
            color: #6c757d;
            margin-top: 2px;
        }

        .job-details {
            display: flex;
            flex-wrap: wrap;
            gap: 20px;
            margin-bottom: 15px;
            padding: 15px 0;
            border-top: 1px solid #f8f9fa;
            border-bottom: 1px solid #f8f9fa;
        }

        .job-detail {
            display: flex;
            align-items: center;
            font-size: 0.95rem;
            color: #495057;
        }

        .job-detail i {
            margin-right: 8px;
            color: #667eea;
            width: 16px;
            text-align: center;
        }

        .job-description {
            color: #6c757d;
            line-height: 1.6;
            margin-bottom: 20px;
            font-size: 0.95rem;
        }

        .job-tags {
            display: flex;
            flex-wrap: wrap;
            gap: 8px;
            margin-bottom: 20px;
        }

        .job-tag {
            background: linear-gradient(135deg, #667eea 0%, #764ba2 100%);
            color: white;
            padding: 4px 12px;
            border-radius: 15px;
            font-size: 0.8rem;
            font-weight: 500;
        }

        .job-actions {
            display: flex;
            justify-content: space-between;
            align-items: center;
        }

        .job-posted {
            font-size: 0.85rem;
            color: #6c757d;
        }

        .btn-apply {
            background: linear-gradient(135deg, #27ae60 0%, #2ecc71 100%);
            border: none;
            color: white;
            padding: 10px 25px;
            border-radius: 8px;
            font-weight: 600;
            transition: all 0.3s ease;
        }

        .btn-apply:hover {
            transform: translateY(-2px);
            box-shadow: 0 5px 15px rgba(39, 174, 96, 0.3);
            color: white;
        }

        .btn-view-details {
            background: transparent;
            border: 2px solid #667eea;
            color: #667eea;
            padding: 8px 20px;
            border-radius: 8px;
            font-weight: 500;
            transition: all 0.3s ease;
            margin-right: 10px;
        }

        .btn-view-details:hover {
            background: #667eea;
            color: white;
        }

        .urgency-badge {
            position: absolute;
            top: 15px;
            right: 15px;
            padding: 4px 12px;
            border-radius: 15px;
            font-size: 0.75rem;
            font-weight: 600;
        }

        .urgency-high {
            background: #e74c3c;
            color: white;
        }

        .urgency-medium {
            background: #f39c12;
            color: white;
        }

        .urgency-low {
            background: #95a5a6;
            color: white;
        }

        .no-jobs {
            text-align: center;
            padding: 60px 20px;
            color: #6c757d;
        }

        .no-jobs i {
            font-size: 4rem;
            margin-bottom: 20px;
            color: #dee2e6;
        }

        .no-jobs h4 {
            font-weight: 600;
            margin-bottom: 10px;
        }

        .pagination-wrapper {
            display: flex;
            justify-content: center;
            margin-top: 40px;
        }

        .page-link {
            border: none;
            padding: 10px 15px;
            margin: 0 2px;
            border-radius: 8px;
            color: #667eea;
            font-weight: 500;
            transition: all 0.3s ease;
        }

        .page-link:hover, .page-item.active .page-link {
            background: #667eea;
            color: white;
        }

        /* Modal Styles */
        .modal-content {
            border-radius: 20px;
            border: none;
            box-shadow: 0 15px 35px rgba(0,0,0,0.2);
        }

        .modal-header {
            background: linear-gradient(135deg, #667eea 0%, #764ba2 100%);
            color: white;
            border-radius: 20px 20px 0 0;
            border-bottom: none;
            padding: 25px 30px;
        }

        .modal-title {
            font-weight: 700;
            font-size: 1.5rem;
        }

        .btn-close {
            filter: invert(1) grayscale(100%) brightness(200%);
        }

        .modal-body {
            padding: 30px;
        }

        .detail-section {
            margin-bottom: 25px;
        }

        .detail-title {
            font-size: 1.1rem;
            font-weight: 600;
            color: #2c3e50;
            margin-bottom: 15px;
            display: flex;
            align-items: center;
        }

        .detail-title i {
            margin-right: 10px;
            color: #667eea;
            width: 20px;
        }

        .detail-grid {
            display: grid;
            grid-template-columns: repeat(auto-fit, minmax(200px, 1fr));
            gap: 15px;
            margin-bottom: 20px;
        }

        .detail-item {
            background: #f8f9fa;
            padding: 15px;
            border-radius: 10px;
            border-left: 4px solid #667eea;
        }

        .detail-label {
            font-size: 0.85rem;
            color: #6c757d;
            margin-bottom: 5px;
            font-weight: 500;
        }

        .detail-value {
            font-size: 1rem;
            color: #2c3e50;
            font-weight: 600;
        }

        .detail-description {
            background: #f8f9fa;
            padding: 20px;
            border-radius: 10px;
            line-height: 1.6;
            color: #495057;
        }

        .modal-tags {
            display: flex;
            flex-wrap: wrap;
            gap: 8px;
        }

        .modal-tag {
            background: linear-gradient(135deg, #667eea 0%, #764ba2 100%);
            color: white;
            padding: 6px 15px;
            border-radius: 20px;
            font-size: 0.85rem;
            font-weight: 500;
        }

        .modal-footer {
            padding: 20px 30px 30px;
            border-top: none;
        }

        .modal-footer .btn {
            padding: 12px 30px;
            border-radius: 10px;
            font-weight: 600;
            transition: all 0.3s ease;
        }

        .modal-footer .btn-primary {
            background: linear-gradient(135deg, #27ae60 0%, #2ecc71 100%);
            border: none;
        }

        .modal-footer .btn-primary:hover {
            transform: translateY(-2px);
            box-shadow: 0 5px 15px rgba(39, 174, 96, 0.3);
        }

        @media (max-width: 768px) {
            .page-title {
                font-size: 2rem;
            }
            
            .job-header {
                flex-direction: column;
                align-items: flex-start;
            }
            
            .job-budget {
                text-align: left;
                margin-top: 10px;
            }
            
            .job-details {
                flex-direction: column;
                gap: 10px;
            }
            
            .job-actions {
                flex-direction: column;
                gap: 15px;
                align-items: stretch;
            }
            
            .filters-section .row {
                margin: 0;
            }
            
            .filters-section .col-md-3 {
                padding: 0 15px;
                margin-bottom: 15px;
            }

            .detail-grid {
                grid-template-columns: 1fr;
            }

            .modal-body {
                padding: 20px;
            }
        }
    </style>
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <!-- Page Header -->
    <div class="page-header">
        <div class="container-fluid">
            <h1 class="page-title">
                <i class="fas fa-briefcase me-3"></i>
                Available Jobs
            </h1>
            <p class="page-subtitle">Discover photography opportunities that match your skills</p>
        </div>
    </div>

    <!-- Filters Section -->
    <div class="filters-section">
        <h3 class="filters-title">
            <i class="fas fa-filter"></i>
            Filter Jobs
        </h3>
        <div class="row">
            <div class="col-md-3">
                <div class="filter-group">
                    <label class="filter-label">Search</label>
                    <asp:TextBox ID="txtSearch" runat="server" CssClass="form-control" 
                        placeholder="Search jobs, clients, locations..."></asp:TextBox>
                </div>
            </div>
            <div class="col-md-3">
                <div class="filter-group">
                    <label class="filter-label">Category</label>
                    <asp:DropDownList ID="ddlCategory" runat="server" CssClass="form-select">
                        <asp:ListItem Value="">All Categories</asp:ListItem>
                        <asp:ListItem Value="Wedding">Wedding</asp:ListItem>
                        <asp:ListItem Value="Portrait">Portrait</asp:ListItem>
                        <asp:ListItem Value="Event">Event</asp:ListItem>
                        <asp:ListItem Value="Corporate">Corporate</asp:ListItem>
                        <asp:ListItem Value="Product">Product</asp:ListItem>
                        <asp:ListItem Value="Fashion">Fashion</asp:ListItem>
                        <asp:ListItem Value="Real Estate">Real Estate</asp:ListItem>
                    </asp:DropDownList>
                </div>
            </div>
            <div class="col-md-2">
                <div class="filter-group">
                    <label class="filter-label">Budget Range</label>
                    <asp:DropDownList ID="ddlBudget" runat="server" CssClass="form-select">
                        <asp:ListItem Value="">Any Budget</asp:ListItem>
                        <asp:ListItem Value="0-500">$0 - $500</asp:ListItem>
                        <asp:ListItem Value="500-1000">$500 - $1000</asp:ListItem>
                        <asp:ListItem Value="1000-2500">$1000 - $2500</asp:ListItem>
                        <asp:ListItem Value="2500-5000">$2500 - $5000</asp:ListItem>
                        <asp:ListItem Value="5000+">$5000+</asp:ListItem>
                    </asp:DropDownList>
                </div>
            </div>
            <div class="col-md-2">
                <div class="filter-group">
                    <label class="filter-label">Location</label>
                    <asp:TextBox ID="txtLocation" runat="server" CssClass="form-control" 
                        placeholder="City, State"></asp:TextBox>
                </div>
            </div>
            <div class="col-md-2">
                <div class="filter-group">
                    <label class="filter-label">&nbsp;</label>
                    <div class="d-flex gap-2">
                        <asp:Button ID="btnSearch" runat="server" Text="Search" CssClass="btn btn-search flex-fill" 
                            OnClick="btnSearch_Click" />
                        <asp:Button ID="btnClear" runat="server" Text="Clear" CssClass="btn btn-clear" 
                            OnClick="btnClear_Click" />
                    </div>
                </div>
            </div>
        </div>
    </div>

    <!-- Jobs Section -->
    <div class="jobs-section">
        <div class="section-header">
            <div class="jobs-count">
                <asp:Label ID="lblJobsCount" runat="server" Text="24 jobs found"></asp:Label>
            </div>
            <div class="sort-controls">
                <span class="sort-label">Sort by:</span>
                <asp:DropDownList ID="ddlSort" runat="server" CssClass="form-select" style="width: auto;"
                    AutoPostBack="true" OnSelectedIndexChanged="ddlSort_SelectedIndexChanged">
                    <asp:ListItem Value="DatePosted">Newest First</asp:ListItem>
                    <asp:ListItem Value="Budget">Highest Budget</asp:ListItem>
                    <asp:ListItem Value="Deadline">Earliest Deadline</asp:ListItem>
                    <asp:ListItem Value="Distance">Nearest Location</asp:ListItem>
                </asp:DropDownList>
            </div>
        </div>

        <!-- Job Cards Container -->
        <asp:Repeater ID="rptJobs" runat="server">
            <ItemTemplate>
                <div class="job-card">
                    <div class="urgency-badge urgency-<%# Eval("UrgencyLevel").ToString().ToLower() %>">
                        <%# Eval("UrgencyLevel") %> Priority
                    </div>
                    
                    <div class="job-header">
                        <div>
                            <h3 class="job-title"><%# Eval("Title") %></h3>
                            <div class="job-client">
                                <i class="fas fa-user"></i>
                                <%# Eval("ClientName") %>
                            </div>
                        </div>
                        <div class="job-budget">
                            <div class="budget-amount">$<%# Eval("Budget", "{0:N0}") %></div>
                            <div class="budget-label">Budget</div>
                        </div>
                    </div>

                    <div class="job-details">
                        <div class="job-detail">
                            <i class="fas fa-camera"></i>
                            <%# Eval("Category") %>
                        </div>
                        <div class="job-detail">
                            <i class="fas fa-map-marker-alt"></i>
                            <%# Eval("Location") %>
                        </div>
                        <div class="job-detail">
                            <i class="fas fa-calendar"></i>
                            <%# Convert.ToDateTime(Eval("EventDate")).ToString("MMM dd, yyyy") %>
                        </div>
                        <div class="job-detail">
                            <i class="fas fa-clock"></i>
                            <%# Eval("Duration") %> hours
                        </div>
                        <div class="job-detail">
                            <i class="fas fa-users"></i>
                            <%# Eval("GuestCount") %> guests
                        </div>
                    </div>

                    <div class="job-description">
                        <%# Eval("Description").ToString().Length > 150 ? Eval("Description").ToString().Substring(0, 150) + "..." : Eval("Description") %>
                    </div>

                    <div class="job-tags">
                        <asp:Repeater ID="rptTags" runat="server" DataSource='<%# Eval("Tags") %>'>
                            <ItemTemplate>
                                <span class="job-tag"><%# Container.DataItem %></span>
                            </ItemTemplate>
                        </asp:Repeater>
                    </div>

                    <div class="job-actions">
                        <div class="job-posted">
                            Posted <%# GetTimeAgo((DateTime)Eval("DatePosted")) %>
                        </div>
                        <div>
                            <button type="button" class="btn btn-view-details" onclick="viewJobDetails(<%# Eval("JobId") %>)">
                                View Details
                            </button>
                            <button type="button" class="btn btn-apply" onclick="applyForJob(<%# Eval("JobId") %>)">
                                Apply Now
                            </button>
                        </div>
                    </div>
                </div>
            </ItemTemplate>
        </asp:Repeater>

        <!-- No Jobs Message -->
        <asp:Panel ID="pnlNoJobs" runat="server" Visible="false" CssClass="no-jobs">
            <i class="fas fa-search"></i>
            <h4>No Jobs Found</h4>
            <p>Try adjusting your search criteria or check back later for new opportunities.</p>
        </asp:Panel>
    </div>

    <!-- Pagination -->
    <div class="pagination-wrapper">
        <nav aria-label="Jobs pagination">
            <ul class="pagination">
                <li class="page-item">
                    <asp:LinkButton ID="lnkPrevious" runat="server" CssClass="page-link" 
                        OnClick="lnkPrevious_Click">
                        <i class="fas fa-chevron-left"></i>
                    </asp:LinkButton>
                </li>
                <asp:Repeater ID="rptPagination" runat="server">
                    <ItemTemplate>
                        <li class="page-item <%# Convert.ToInt32(Eval("PageNumber")) == GetCurrentPage() ? "active" : "" %>">
                            <asp:LinkButton ID="lnkPage" runat="server" CssClass="page-link"
                                CommandArgument='<%# Eval("PageNumber") %>'
                                OnClick="lnkPage_Click">
                                <%# Eval("PageNumber") %>
                            </asp:LinkButton>
                        </li>
                    </ItemTemplate>
                </asp:Repeater>
                <li class="page-item">
                    <asp:LinkButton ID="lnkNext" runat="server" CssClass="page-link" 
                        OnClick="lnkNext_Click">
                        <i class="fas fa-chevron-right"></i>
                    </asp:LinkButton>
                </li>
            </ul>
        </nav>
    </div>

    <!-- Job Details Modal -->
    <div class="modal fade" id="jobDetailsModal" tabindex="-1" aria-labelledby="jobDetailsModalLabel" aria-hidden="true">
        <div class="modal-dialog modal-lg">
            <div class="modal-content">
                <div class="modal-header">
                    <h5 class="modal-title" id="jobDetailsModalLabel">
                        <i class="fas fa-briefcase me-2"></i>
                        Job Details
                    </h5>
                    <button type="button" class="btn-close" data-bs-dismiss="modal" aria-label="Close"></button>
                </div>
                <div class="modal-body">
                    <!-- Job Title and Client -->
                    <div class="detail-section">
                        <h4 id="modalJobTitle" class="job-title mb-2"></h4>
                        <p class="job-client mb-0">
                            <i class="fas fa-user"></i>
                            <span id="modalClientName"></span>
                        </p>
                    </div>

                    <!-- Job Information Grid -->
                    <div class="detail-section">
                        <div class="detail-title">
                            <i class="fas fa-info-circle"></i>
                            Job Information
                        </div>
                        <div class="detail-grid">
                            <div class="detail-item">
                                <div class="detail-label">Category</div>
                                <div class="detail-value" id="modalCategory"></div>
                            </div>
                            <div class="detail-item">
                                <div class="detail-label">Budget</div>
                                <div class="detail-value" id="modalBudget"></div>
                            </div>
                            <div class="detail-item">
                                <div class="detail-label">Location</div>
                                <div class="detail-value" id="modalLocation"></div>
                            </div>
                            <div class="detail-item">
                                <div class="detail-label">Event Date</div>
                                <div class="detail-value" id="modalEventDate"></div>
                            </div>
                            <div class="detail-item">
                                <div class="detail-label">Duration</div>
                                <div class="detail-value" id="modalDuration"></div>
                            </div>
                            <div class="detail-item">
                                <div class="detail-label">Expected Guests</div>
                                <div class="detail-value" id="modalGuestCount"></div>
                            </div>
                            <div class="detail-item">
                                <div class="detail-label">Priority Level</div>
                                <div class="detail-value" id="modalUrgency"></div>
                            </div>
                            <div class="detail-item">
                                <div class="detail-label">Posted Date</div>
                                <div class="detail-value" id="modalDatePosted"></div>
                            </div>
                        </div>
                    </div>

                    <!-- Job Description -->
                    <div class="detail-section">
                        <div class="detail-title">
                            <i class="fas fa-align-left"></i>
                            Job Description
                        </div>
                        <div class="detail-description" id="modalDescription"></div>
                    </div>

                    <!-- Tags -->
                    <div class="detail-section">
                        <div class="detail-title">
                            <i class="fas fa-tags"></i>
                            Tags
                        </div>
                        <div class="modal-tags" id="modalTags"></div>
                    </div>
                </div>
                <div class="modal-footer">
                    <button type="button" class="btn btn-secondary" data-bs-dismiss="modal">Close</button>
                    <button type="button" class="btn btn-primary" id="modalApplyBtn">
                        <i class="fas fa-paper-plane me-2"></i>
                        Apply for This Job
                    </button>
                </div>
            </div>
        </div>
    </div>

    <!-- Bootstrap JS -->
    <script src="https://cdn.jsdelivr.net/npm/bootstrap@5.1.3/dist/js/bootstrap.bundle.min.js"></script>

    <script>
        // Store job data for modal display
        var jobsData = {};

        function viewJobDetails(jobId) {
            // Get job data from server
            fetch('ViewJobs.aspx/GetJobDetails', {
                method: 'POST',
                headers: {
                    'Content-Type': 'application/json',
                },
                body: JSON.stringify({ jobId: jobId })
            })
            .then(response => response.json())
            .then(data => {
                if (data.d) {
                    populateModal(data.d);
                    var modal = new bootstrap.Modal(document.getElementById('jobDetailsModal'));
                    modal.show();
                }
            })
            .catch(error => {
                console.error('Error:', error);
                alert('Error loading job details. Please try again.');
            });
        }

        function populateModal(job) {
            document.getElementById('modalJobTitle').textContent = job.Title;
            document.getElementById('modalClientName').textContent = job.ClientName;
            document.getElementById('modalCategory').textContent = job.Category;
            document.getElementById('modalBudget').textContent = '$' + job.Budget.toLocaleString();
            document.getElementById('modalLocation').textContent = job.Location;
            document.getElementById('modalEventDate').textContent = new Date(job.EventDate).toLocaleDateString();
            document.getElementById('modalDuration').textContent = job.Duration + ' hours';
            document.getElementById('modalGuestCount').textContent = job.GuestCount + ' guests';
            document.getElementById('modalUrgency').textContent = job.UrgencyLevel + ' Priority';
            document.getElementById('modalDatePosted').textContent = new Date(job.DatePosted).toLocaleDateString();
            document.getElementById('modalDescription').textContent = job.Description;
            
            // Populate tags
            const tagsContainer = document.getElementById('modalTags');
            tagsContainer.innerHTML = '';
            if (job.Tags && job.Tags.length > 0) {
                job.Tags.forEach(tag => {
                    const tagSpan = document.createElement('span');
                    tagSpan.className = 'modal-tag';
                    tagSpan.textContent = tag;
                    tagsContainer.appendChild(tagSpan);
                });
            }
            
            // Set apply button action
            document.getElementById('modalApplyBtn').onclick = function() {
                applyForJob(job.JobId);
            };
        }

        function applyForJob(jobId) {
            // Show confirmation dialog
            if (confirm('Do you want to apply for this job?')) {
                // If user confirms, submit application directly
                fetch('ViewJobs.aspx/SubmitJobApplication', {
                    method: 'POST',
                    headers: {
                        'Content-Type': 'application/json',
                    },
                    body: JSON.stringify({
                        jobId: jobId,
                        message: "I am interested in this photography opportunity and would like to apply for this position."
                    })
                })
                    .then(response => response.json())
                    .then(data => {
                        if (data.d && data.d.success) {
                            alert('Application submitted successfully!');
                            // Redirect to client's view applications page
                            //window.location.href = '../Client/ViewJobs.aspx';
                        } else {
                            alert('Error submitting application: ' + (data.d ? data.d.message : 'Unknown error'));
                        }
                    })
                    .catch(error => {
                        console.error('Error:', error);
                        alert('Error submitting application. Please try again.');
                    });
            }
            // If user cancels, do nothing
        }

        // Auto-submit search when Enter is pressed
        document.getElementById('<%= txtSearch.ClientID %>').addEventListener('keypress', function(e) {
            if (e.key === 'Enter') {
                e.preventDefault();
                document.getElementById('<%= btnSearch.ClientID %>').click();
            }
        });
    </script>
</asp:Content>