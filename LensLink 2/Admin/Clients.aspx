<%@ Page Title="Manage Clients" Language="C#" MasterPageFile="~/Admin/AdminSite.Master" AutoEventWireup="true" CodeBehind="Clients.aspx.cs" Inherits="LensLink_2.Admin.Clients" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <style>
        .clients-header {
            background: linear-gradient(135deg, #28a745 0%, #20c997 100%);
            color: white;
            padding: 20px;
            border-radius: 8px;
            margin-bottom: 20px;
        }
        
        .stats-card {
            background: white;
            padding: 20px;
            border-radius: 8px;
            box-shadow: 0 2px 10px rgba(0,0,0,0.1);
            text-align: center;
            margin-bottom: 20px;
        }
        
        .stats-number {
            font-size: 2.5em;
            font-weight: bold;
            color: #28a745;
        }
        
        .filter-panel {
            background: #f8f9fa;
            padding: 20px;
            border-radius: 8px;
            margin-bottom: 20px;
        }
        
        .client-grid {
            background: white;
            border-radius: 8px;
            overflow: hidden;
            box-shadow: 0 2px 10px rgba(0,0,0,0.1);
        }
        
        .grid-header {
            background: #343a40 !important;
            color: white !important;
            font-weight: bold;
        }
        
        .btn-action {
            margin: 2px;
            padding: 6px 12px;
            border: none;
            border-radius: 4px;
            cursor: pointer;
            font-size: 12px;
            text-decoration: none;
            display: inline-block;
        }
        
        .btn-view { background-color: #17a2b8; color: white; }
        .btn-edit { background-color: #ffc107; color: black; }
        .btn-delete { background-color: #dc3545; color: white; }
        
        .client-form {
            background: white;
            padding: 30px;
            border-radius: 8px;
            box-shadow: 0 2px 10px rgba(0,0,0,0.1);
            margin-bottom: 20px;
        }
        
        .form-section {
            margin-bottom: 25px;
        }
        
        .form-section h5 {
            color: #333;
            border-bottom: 2px solid #28a745;
            padding-bottom: 5px;
            margin-bottom: 15px;
        }
        
        .client-info {
            line-height: 1.3;
        }
        
        .client-info .client-name {
            font-weight: bold;
            color: #333;
            font-size: 16px;
        }
        
        .client-info .company-name {
            color: #666;
            font-style: italic;
            margin-bottom: 5px;
        }
        
        .client-info .contact-info {
            font-size: 12px;
            color: #888;
        }
        
        .address-info {
            font-size: 13px;
            line-height: 1.2;
        }
        
        .table th {
            background-color: #343a40 !important;
            color: white !important;
            border: none !important;
            padding: 12px 8px !important;
            font-weight: bold;
        }
        
        .table td {
            padding: 12px 8px !important;
            vertical-align: middle !important;
            border-bottom: 1px solid #dee2e6 !important;
        }
        
        .table-striped tbody tr:nth-of-type(odd) {
            background-color: #f8f9fa;
        }
        
        .table-hover tbody tr:hover {
            background-color: #e9ecef;
        }
        
        .bio-preview {
            max-width: 300px;
            overflow: hidden;
            text-overflow: ellipsis;
            white-space: nowrap;
            font-size: 12px;
            color: #666;
        }
        
        .required-field {
            color: #dc3545;
        }
        
        .form-buttons {
            text-align: right;
            padding-top: 20px;
            border-top: 1px solid #dee2e6;
        }
        
        .badge {
            padding: 5px 10px;
            border-radius: 4px;
            font-size: 12px;
            font-weight: bold;
        }
        
        .badge-info { background-color: #17a2b8; color: white; }
        .badge-secondary { background-color: #6c757d; color: white; }
        
        .alert {
            padding: 15px;
            margin-bottom: 20px;
            border: 1px solid transparent;
            border-radius: 4px;
        }
        
        .alert-success {
            color: #155724;
            background-color: #d4edda;
            border-color: #c3e6cb;
        }
        
        .alert-danger {
            color: #721c24;
            background-color: #f8d7da;
            border-color: #f5c6cb;
        }
    </style>
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <div class="clients-header">
        <h1><i class="fas fa-users"></i> Client Management</h1>
        <p>Manage client profiles, information, and contact details</p>
    </div>

    <!-- Statistics Dashboard -->
    <div class="row">
        <div class="col-md-3">
            <div class="stats-card">
                <div class="stats-number">
                    <asp:Label ID="lblTotalClients" runat="server" Text="0"></asp:Label>
                </div>
                <div>Total Clients</div>
            </div>
        </div>
        <div class="col-md-3">
            <div class="stats-card">
                <div class="stats-number text-info">
                    <asp:Label ID="lblCompanyClients" runat="server" Text="0"></asp:Label>
                </div>
                <div>Company Clients</div>
            </div>
        </div>
        <div class="col-md-3">
            <div class="stats-card">
                <div class="stats-number text-warning">
                    <asp:Label ID="lblIndividualClients" runat="server" Text="0"></asp:Label>
                </div>
                <div>Individual Clients</div>
            </div>
        </div>
        <div class="col-md-3">
            <div class="stats-card">
                <div class="stats-number text-success">
                    <asp:Label ID="lblNewThisMonth" runat="server" Text="0"></asp:Label>
                </div>
                <div>New This Month</div>
            </div>
        </div>
    </div>

    <!-- Client Form Panel -->
    <asp:Panel ID="pnlClientForm" runat="server" Visible="false" CssClass="client-form">
        <div class="d-flex justify-content-between align-items-center mb-4">
            <h4><i class="fas fa-user-plus"></i> <asp:Label ID="lblFormTitle" runat="server" Text="Add New Client"></asp:Label></h4>
            <asp:Button ID="btnCancelForm" runat="server" Text="Cancel" CssClass="btn btn-secondary" OnClick="btnCancelForm_Click" />
        </div>
        
        <div class="row">
            <div class="col-md-6">
                <div class="form-section">
                    <h5>Personal Information</h5>
                    
                    <div class="form-group mb-3">
                        <label><strong>First Name <span class="required-field">*</span></strong></label>
                        <asp:TextBox ID="txtFirstName" runat="server" CssClass="form-control" placeholder="Enter first name" MaxLength="100"></asp:TextBox>
                        <asp:RequiredFieldValidator ID="rfvFirstName" runat="server" ControlToValidate="txtFirstName" 
                            ErrorMessage="First name is required" CssClass="text-danger" Display="Dynamic" ValidationGroup="ClientForm"></asp:RequiredFieldValidator>
                    </div>
                    
                    <div class="form-group mb-3">
                        <label><strong>Last Name <span class="required-field">*</span></strong></label>
                        <asp:TextBox ID="txtLastName" runat="server" CssClass="form-control" placeholder="Enter last name" MaxLength="100"></asp:TextBox>
                        <asp:RequiredFieldValidator ID="rfvLastName" runat="server" ControlToValidate="txtLastName" 
                            ErrorMessage="Last name is required" CssClass="text-danger" Display="Dynamic" ValidationGroup="ClientForm"></asp:RequiredFieldValidator>
                    </div>
                    
                    <div class="form-group mb-3">
                        <label><strong>Email Address <span class="required-field">*</span></strong></label>
                        <asp:TextBox ID="txtEmail" runat="server" CssClass="form-control" TextMode="Email" placeholder="Enter email address" MaxLength="255"></asp:TextBox>
                        <asp:RequiredFieldValidator ID="rfvEmail" runat="server" ControlToValidate="txtEmail" 
                            ErrorMessage="Email address is required" CssClass="text-danger" Display="Dynamic" ValidationGroup="ClientForm"></asp:RequiredFieldValidator>
                        <asp:RegularExpressionValidator ID="revEmail" runat="server" ControlToValidate="txtEmail"
                            ErrorMessage="Please enter a valid email address" CssClass="text-danger" Display="Dynamic" ValidationGroup="ClientForm"
                            ValidationExpression="\w+([-+.']\w+)*@\w+([-.]\w+)*\.\w+([-.]\w+)*"></asp:RegularExpressionValidator>
                    </div>
                    
                    <div class="form-group mb-3">
                        <label><strong>Phone Number</strong></label>
                        <asp:TextBox ID="txtPhoneNumber" runat="server" CssClass="form-control" placeholder="Enter phone number" MaxLength="20"></asp:TextBox>
                    </div>
                    
                    <div class="form-group mb-3">
                        <label><strong>Company Name</strong></label>
                        <asp:TextBox ID="txtCompanyName" runat="server" CssClass="form-control" placeholder="Enter company name (optional)" MaxLength="255"></asp:TextBox>
                    </div>
                </div>
            </div>
            
            <div class="col-md-6">
                <div class="form-section">
                    <h5>Address Information</h5>
                    
                    <div class="form-group mb-3">
                        <label><strong>Street Address</strong></label>
                        <asp:TextBox ID="txtAddress" runat="server" CssClass="form-control" placeholder="Enter street address" MaxLength="255"></asp:TextBox>
                    </div>
                    
                    <div class="row">
                        <div class="col-md-8">
                            <div class="form-group mb-3">
                                <label><strong>City</strong></label>
                                <asp:TextBox ID="txtCity" runat="server" CssClass="form-control" placeholder="Enter city" MaxLength="100"></asp:TextBox>
                            </div>
                        </div>
                        <div class="col-md-4">
                            <div class="form-group mb-3">
                                <label><strong>Zip Code</strong></label>
                                <asp:TextBox ID="txtZipCode" runat="server" CssClass="form-control" placeholder="Zip code" MaxLength="20"></asp:TextBox>
                            </div>
                        </div>
                    </div>
                    
                    <div class="form-group mb-3">
                        <label><strong>State</strong></label>
                        <asp:TextBox ID="txtState" runat="server" CssClass="form-control" placeholder="Enter state" MaxLength="100"></asp:TextBox>
                    </div>
                </div>
            </div>
        </div>
        
        <div class="form-section">
            <h5>Additional Information</h5>
            <div class="form-group">
                <label><strong>Bio / Notes</strong></label>
                <asp:TextBox ID="txtBio" runat="server" CssClass="form-control" TextMode="MultiLine" Rows="4" 
                    placeholder="Enter client bio, notes, or additional information..."></asp:TextBox>
            </div>
        </div>
        
        <div class="form-buttons">
            <asp:Button ID="btnSaveClient" runat="server" Text="Save Client" CssClass="btn btn-primary" 
                OnClick="btnSaveClient_Click" ValidationGroup="ClientForm" />
            <asp:Button ID="btnCancelForm2" runat="server" Text="Cancel" CssClass="btn btn-secondary" 
                OnClick="btnCancelForm_Click" CausesValidation="false" />
            <asp:HiddenField ID="hfClientID" runat="server" />
            <asp:HiddenField ID="hfUserID" runat="server" />
        </div>
    </asp:Panel>

    <!-- Filter Panel -->
    <div class="filter-panel">
        <div class="row">
            <div class="col-md-3">
                <label><strong>Search:</strong></label>
                <asp:TextBox ID="txtSearch" runat="server" CssClass="form-control" placeholder="Name, email, company..."></asp:TextBox>
            </div>
            <div class="col-md-2">
                <label><strong>Client Type:</strong></label>
                <asp:DropDownList ID="ddlClientType" runat="server" CssClass="form-control">
                    <asp:ListItem Value="" Text="All Clients"></asp:ListItem>
                    <asp:ListItem Value="Individual" Text="Individual"></asp:ListItem>
                    <asp:ListItem Value="Company" Text="Company"></asp:ListItem>
                </asp:DropDownList>
            </div>
            <div class="col-md-2">
                <label><strong>State:</strong></label>
                <asp:DropDownList ID="ddlState" runat="server" CssClass="form-control">
                    <asp:ListItem Value="" Text="All States"></asp:ListItem>
                </asp:DropDownList>
            </div>
            <div class="col-md-2">
                <label><strong>Sort By:</strong></label>
                <asp:DropDownList ID="ddlSortBy" runat="server" CssClass="form-control">
                    <asp:ListItem Value="FirstName" Text="First Name"></asp:ListItem>
                    <asp:ListItem Value="LastName" Text="Last Name"></asp:ListItem>
                    <asp:ListItem Value="CompanyName" Text="Company"></asp:ListItem>
                    <asp:ListItem Value="Email" Text="Email"></asp:ListItem>
                    <asp:ListItem Value="CreatedAt" Text="Newest First"></asp:ListItem>
                </asp:DropDownList>
            </div>
            <div class="col-md-3">
                <label>&nbsp;</label>
                <div class="form-control" style="border: none; background: none;">
                    <asp:Button ID="btnAddClient" runat="server" Text="Add New Client" CssClass="btn btn-success" OnClick="btnAddClient_Click" />
                    <asp:Button ID="btnFilter" runat="server" Text="Filter" CssClass="btn btn-primary" OnClick="btnFilter_Click" />
                    <asp:Button ID="btnReset" runat="server" Text="Reset" CssClass="btn btn-secondary" OnClick="btnReset_Click" />
                    <asp:Button ID="btnExport" runat="server" Text="Export" CssClass="btn btn-info" OnClick="btnExport_Click" />
                </div>
            </div>
        </div>
    </div>

    <!-- Clients Grid -->
    <div class="client-grid">
        <asp:GridView ID="gvClients" runat="server" 
            CssClass="table table-striped table-hover"
            AutoGenerateColumns="false"
            AllowPaging="true"
            PageSize="15"
            AllowSorting="true"
            OnPageIndexChanging="gvClients_PageIndexChanging"
            OnSorting="gvClients_Sorting"
            OnRowCommand="gvClients_RowCommand"
            OnRowDataBound="gvClients_RowDataBound"
            DataKeyNames="ClientID,UserID">
            
            <HeaderStyle CssClass="grid-header" />
            <PagerStyle CssClass="d-flex justify-content-center" HorizontalAlign="Center" />
            
            <Columns>
                <asp:BoundField DataField="ClientID" HeaderText="ID" SortExpression="ClientID" ItemStyle-Width="50px" ItemStyle-CssClass="text-center" />
                
                <asp:TemplateField HeaderText="Client Information" SortExpression="FirstName" ItemStyle-Width="250px">
                    <ItemTemplate>
                        <div class="client-info">
                            <div class="client-name"><%# GetFullName(Eval("FirstName"), Eval("LastName")) %></div>
                            <%# !string.IsNullOrEmpty(Eval("CompanyName").ToString()) ? "<div class='company-name'>" + Eval("CompanyName") + "</div>" : "" %>
                            <div class="contact-info">
                                <i class="fas fa-envelope"></i> <%# Eval("Email") %>
                                <%# !string.IsNullOrEmpty(Eval("PhoneNumber").ToString()) ? "<br/><i class='fas fa-phone'></i> " + FormatPhoneNumber(Eval("PhoneNumber").ToString()) : "" %>
                            </div>
                        </div>
                    </ItemTemplate>
                </asp:TemplateField>
                
                <asp:TemplateField HeaderText="Address" ItemStyle-Width="200px">
                    <ItemTemplate>
                        <div class="address-info">
                            <%# GetFormattedAddress(Eval("Address"), Eval("City"), Eval("State"), Eval("ZipCode")) %>
                        </div>
                    </ItemTemplate>
                </asp:TemplateField>
                
                <asp:TemplateField HeaderText="Bio" ItemStyle-Width="250px">
                    <ItemTemplate>
                        <div class="bio-preview" title='<%# Eval("Bio") %>'>
                            <%# GetBioPreview(Eval("Bio")) %>
                        </div>
                    </ItemTemplate>
                </asp:TemplateField>
                
                <asp:TemplateField HeaderText="Type" SortExpression="CompanyName" ItemStyle-Width="80px" ItemStyle-CssClass="text-center">
                    <ItemTemplate>
                        <span class='<%# GetClientTypeClass(Eval("CompanyName")) %>'>
                            <%# GetClientType(Eval("CompanyName")) %>
                        </span>
                    </ItemTemplate>
                </asp:TemplateField>
                
                <asp:BoundField DataField="CreatedAt" HeaderText="Created" SortExpression="CreatedAt" DataFormatString="{0:MM/dd/yyyy}" ItemStyle-Width="100px" />
                
                <asp:TemplateField HeaderText="Actions" ItemStyle-Width="150px" ItemStyle-CssClass="text-center">
                    <ItemTemplate>
                        <asp:Button ID="btnView" runat="server" 
                            CommandName="ViewClient" 
                            CommandArgument='<%# Eval("ClientID") %>'
                            Text="View" 
                            CssClass="btn-action btn-view" 
                            ToolTip="View client details" />
                            
                        <asp:Button ID="btnEdit" runat="server" 
                            CommandName="EditClient" 
                            CommandArgument='<%# Eval("ClientID") %>'
                            Text="Edit" 
                            CssClass="btn-action btn-edit" 
                            ToolTip="Edit client information" />
                            
                        <asp:Button ID="btnDelete" runat="server" 
                            CommandName="DeleteClient" 
                            CommandArgument='<%# Eval("ClientID") %>'
                            Text="Delete" 
                            CssClass="btn-action btn-delete"
                            ToolTip="Delete client"
                            OnClientClick="return confirm('Are you sure you want to delete this client? This action cannot be undone.');" />
                    </ItemTemplate>
                </asp:TemplateField>
            </Columns>
            
            <EmptyDataTemplate>
                <div class="text-center p-5">
                    <i class="fas fa-users fa-4x text-muted mb-3"></i>
                    <h5 class="text-muted">No clients found</h5>
                    <p class="text-muted">No clients match your current search criteria.</p>
                    <asp:Button ID="btnAddFirstClient" runat="server" Text="Add First Client" CssClass="btn btn-success" OnClick="btnAddClient_Click" />
                </div>
            </EmptyDataTemplate>
        </asp:GridView>
    </div>
</asp:Content>