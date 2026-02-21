<%@ Page Title="My Portfolio" Language="C#" MasterPageFile="~/Photographer/PhotographerSite.Master" AutoEventWireup="true" CodeBehind="Portfolio.aspx.cs" Inherits="LensLink_2.Photographer.Portfolio" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <link href="https://cdnjs.cloudflare.com/ajax/libs/font-awesome/6.0.0/css/all.min.css" rel="stylesheet">
    <link href="https://fonts.googleapis.com/css2?family=Poppins:wght@300;400;500;600;700&display=swap" rel="stylesheet">
    <style>
        * {
            margin: 0;
            padding: 0;
            box-sizing: border-box;
        }

        body {
            font-family: 'Poppins', sans-serif;
            background-color: #f8f9fa;
            color: #333;
            line-height: 1.6;
        }

        .container {
            max-width: 1200px;
            margin: 0 auto;
            padding: 0 15px;
        }

        /* Header Section */
        .header-section {
            background: linear-gradient(135deg, #2c3e50 0%, #4a6b8a 100%);
            color: white;
            padding: 80px 0 60px;
            text-align: center;
            position: relative;
            overflow: hidden;
        }

        .header-section::before {
            content: '';
            position: absolute;
            top: 0;
            left: 0;
            right: 0;
            bottom: 0;
            background: url('data:image/svg+xml;utf8,<svg xmlns="http://www.w3.org/2000/svg" viewBox="0 0 100 100" preserveAspectRatio="none"><path d="M0,0 L100,0 L100,100 Z" fill="rgba(255,255,255,0.05)"/></svg>');
            background-size: cover;
        }

        .header-content {
            position: relative;
            z-index: 1;
        }

        .profile-image-container {
            position: relative;
            display: inline-block;
            margin-bottom: 30px;
        }

        .profile-image {
            width: 180px;
            height: 180px;
            border-radius: 50%;
            border: 4px solid white;
            object-fit: cover;
            box-shadow: 0 8px 25px rgba(0, 0, 0, 0.2);
        }

        .edit-profile-btn {
            position: absolute;
            bottom: 10px;
            right: 10px;
            background-color: #3498db;
            border: 2px solid white;
            border-radius: 50%;
            width: 40px;
            height: 40px;
            display: flex;
            align-items: center;
            justify-content: center;
            cursor: pointer;
            color: white;
            transition: all 0.3s ease;
        }

        .edit-profile-btn:hover {
            background-color: #2980b9;
            transform: scale(1.1);
        }

        .header-name {
            font-size: 2.8rem;
            font-weight: 700;
            margin-bottom: 10px;
            text-shadow: 1px 1px 3px rgba(0, 0, 0, 0.3);
        }

        .header-title {
            font-size: 1.4rem;
            color: rgba(255, 255, 255, 0.9);
            margin-bottom: 20px;
            font-weight: 400;
        }

        .status-badge {
            display: inline-flex;
            align-items: center;
            gap: 8px;
            padding: 10px 20px;
            border-radius: 25px;
            font-weight: 500;
            font-size: 0.9rem;
            backdrop-filter: blur(10px);
            background-color: rgba(255, 255, 255, 0.15);
        }

        .status-available {
            background-color: rgba(39, 174, 96, 0.8);
        }

        .status-busy {
            background-color: rgba(231, 76, 60, 0.8);
        }

        /* Edit Profile Button in Header */
        .header-actions {
            margin-top: 20px;
        }

        .edit-profile-header-btn {
            background: rgba(255, 255, 255, 0.2);
            border: 2px solid rgba(255, 255, 255, 0.3);
            color: white;
            padding: 12px 24px;
            border-radius: 25px;
            cursor: pointer;
            font-weight: 600;
            transition: all 0.3s ease;
            backdrop-filter: blur(10px);
            display: inline-flex;
            align-items: center;
            gap: 10px;
        }

        .edit-profile-header-btn:hover {
            background: rgba(255, 255, 255, 0.3);
            border-color: rgba(255, 255, 255, 0.5);
            transform: translateY(-2px);
            box-shadow: 0 5px 20px rgba(0, 0, 0, 0.2);
        }

        /* Main Content */
        .main-content {
            padding: 60px 0;
        }

        .content-grid {
            display: grid;
            grid-template-columns: 1fr 1fr;
            gap: 30px;
        }

        .info-card {
            background: white;
            border-radius: 12px;
            padding: 30px;
            box-shadow: 0 5px 20px rgba(0, 0, 0, 0.08);
            transition: transform 0.3s ease, box-shadow 0.3s ease;
        }

        .info-card:hover {
            transform: translateY(-5px);
            box-shadow: 0 10px 30px rgba(0, 0, 0, 0.12);
        }

        .section-title {
            font-size: 1.5rem;
            font-weight: 600;
            margin-bottom: 20px;
            display: flex;
            align-items: center;
            gap: 10px;
            color: #2c3e50;
            padding-bottom: 15px;
            border-bottom: 2px solid #3498db;
        }

        .section-title i {
            color: #3498db;
            font-size: 1.3rem;
        }

        .info-grid {
            display: grid;
            grid-template-columns: 1fr;
            gap: 15px;
        }

        .info-item {
            background-color: #f8f9fa;
            border-radius: 8px;
            padding: 15px;
            border-left: 4px solid #3498db;
        }

        .info-label {
            font-size: 0.8rem;
            text-transform: uppercase;
            color: #666;
            margin-bottom: 5px;
            font-weight: 600;
            letter-spacing: 0.5px;
        }

        .info-value {
            font-size: 1rem;
            color: #2c3e50;
            font-weight: normal;
        }

        .bio-text {
            font-size: 1rem;
            line-height: 1.6;
            color: #555;
        }

        .portfolio-section {
            grid-column: 1 / -1;
            margin-top: 40px;
        }

        .category-filter {
            display: flex;
            justify-content: center;
            gap: 10px;
            margin-bottom: 30px;
            flex-wrap: wrap;
        }

        .filter-btn {
            padding: 10px 20px;
            border: 2px solid #3498db;
            background-color: white;
            color: #3498db;
            border-radius: 25px;
            cursor: pointer;
            font-weight: 600;
            text-transform: uppercase;
            font-size: 0.8rem;
            transition: all 0.3s ease;
        }

        .filter-btn:hover,
        .filter-btn.active {
            background-color: #3498db;
            color: white;
            transform: translateY(-2px);
            box-shadow: 0 5px 15px rgba(52, 152, 219, 0.3);
        }

        .gallery-grid {
            display: grid;
            grid-template-columns: repeat(auto-fill, minmax(280px, 1fr));
            gap: 25px;
            margin-top: 30px;
        }

        .gallery-item {
            position: relative;
            border-radius: 12px;
            overflow: hidden;
            background: white;
            box-shadow: 0 5px 15px rgba(0, 0, 0, 0.08);
            transition: transform 0.3s ease, box-shadow 0.3s ease;
        }

        .gallery-item:hover {
            transform: translateY(-5px);
            box-shadow: 0 15px 30px rgba(0, 0, 0, 0.15);
        }

        .gallery-image {
            width: 100%;
            height: 250px;
            object-fit: cover;
            transition: transform 0.5s ease;
        }

        .gallery-item:hover .gallery-image {
            transform: scale(1.05);
        }

        .gallery-overlay {
            position: absolute;
            bottom: 0;
            left: 0;
            right: 0;
            background: linear-gradient(to top, rgba(0,0,0,0.9) 0%, rgba(0,0,0,0.5) 60%, transparent 100%);
            color: white;
            padding: 20px;
            transform: translateY(0);
            transition: transform 0.3s ease;
        }

        .gallery-title {
            font-size: 1.1rem;
            font-weight: 600;
            margin-bottom: 5px;
        }

        .gallery-description {
            font-size: 0.9rem;
            color: #ddd;
            display: -webkit-box;
            -webkit-line-clamp: 2;
            -webkit-box-orient: vertical;
            overflow: hidden;
        }

        .gallery-actions {
            position: absolute;
            top: 15px;
            right: 15px;
            display: flex;
            gap: 8px;
            opacity: 0;
            transition: opacity 0.3s ease;
        }

        .gallery-item:hover .gallery-actions {
            opacity: 1;
        }

        .action-btn {
            background-color: rgba(255, 255, 255, 0.9);
            border: none;
            border-radius: 50%;
            width: 35px;
            height: 35px;
            display: inline-flex;
            align-items: center;
            justify-content: center;
            cursor: pointer;
            color: #333;
            transition: all 0.3s ease;
            box-shadow: 0 3px 10px rgba(0, 0, 0, 0.2);
        }

        .action-btn:hover {
            transform: scale(1.1);
            box-shadow: 0 5px 15px rgba(0, 0, 0, 0.3);
        }

        .edit-btn:hover {
            background-color: #3498db;
            color: white;
        }

        .delete-btn:hover {
            background-color: #e74c3c;
            color: white;
        }

        .form-control {
            width: 100%;
            padding: 12px 15px;
            border: 1px solid #ddd;
            background-color: white;
            color: #333;
            border-radius: 8px;
            font-size: 1rem;
            transition: border-color 0.3s ease, box-shadow 0.3s ease;
        }

        .form-control:focus {
            outline: none;
            border-color: #3498db;
            box-shadow: 0 0 0 3px rgba(52, 152, 219, 0.2);
        }

        .btn {
            padding: 12px 24px;
            border: none;
            border-radius: 8px;
            cursor: pointer;
            font-weight: 600;
            text-decoration: none;
            display: inline-flex;
            align-items: center;
            gap: 8px;
            font-size: 1rem;
            transition: all 0.3s ease;
        }

        .btn:hover {
            transform: translateY(-2px);
            box-shadow: 0 5px 15px rgba(0, 0, 0, 0.15);
        }

        .btn-primary {
            background-color: #3498db;
            color: white;
        }

        .btn-primary:hover {
            background-color: #2980b9;
        }

        .btn-success {
            background-color: #27ae60;
            color: white;
        }

        .btn-success:hover {
            background-color: #229954;
        }

        .btn-secondary {
            background-color: #95a5a6;
            color: white;
        }

        .btn-secondary:hover {
            background-color: #7f8c8d;
        }

        .upload-area {
            display: flex;
            gap: 15px;
            align-items: center;
            flex-wrap: wrap;
            margin-bottom: 15px;
        }

        .pricing-grid {
            display: grid;
            grid-template-columns: 1fr;
            gap: 15px;
            margin-bottom: 30px;
        }

        .pricing-item {
            background-color: #f8f9fa;
            border: 1px solid #e9ecef;
            border-radius: 8px;
            padding: 20px;
            display: flex;
            justify-content: space-between;
            align-items: center;
            transition: all 0.3s ease;
        }

        .pricing-item:hover {
            background-color: #e9ecef;
            transform: translateX(5px);
        }

        .pricing-category {
            display: flex;
            align-items: center;
            gap: 10px;
            font-size: 1rem;
            font-weight: 600;
            color: #2c3e50;
        }

        .pricing-category i {
            color: #3498db;
            font-size: 1.1rem;
        }

        .pricing-controls {
            display: flex;
            align-items: center;
            gap: 20px;
        }

        .price-display {
            display: flex;
            align-items: baseline;
            gap: 5px;
        }

        .currency {
            font-size: 1rem;
            color: #27ae60;
            font-weight: 600;
        }

        .price-value {
            font-size: 1.5rem;
            font-weight: 600;
            color: #27ae60;
        }

        .price-unit {
            font-size: 0.8rem;
            color: #666;
        }

        .price-actions {
            display: flex;
            gap: 10px;
        }

        .btn-sm {
            padding: 8px 16px;
            font-size: 0.9rem;
        }

        .add-pricing-section {
            border-top: 1px solid #ddd;
            padding-top: 30px;
            margin-top: 30px;
        }

        .add-pricing-section h3 {
            font-size: 1.3rem;
            margin-bottom: 20px;
            color: #2c3e50;
        }

        .no-images-message {
            text-align: center;
            padding: 60px 20px;
            color: #666;
            font-size: 1.1rem;
            background-color: #f8f9fa;
            border-radius: 12px;
            grid-column: 1 / -1;
        }

        .modal-overlay {
            position: fixed;
            top: 0;
            left: 0;
            width: 100%;
            height: 100%;
            background-color: rgba(0, 0, 0, 0.5);
            display: none;
            z-index: 1000;
            align-items: center;
            justify-content: center;
            padding: 20px;
        }

        .modal-overlay.active {
            display: flex;
        }

        .modal-content {
            background-color: white;
            border-radius: 12px;
            padding: 30px;
            max-width: 600px;
            width: 100%;
            max-height: 90vh;
            overflow-y: auto;
            box-shadow: 0 15px 50px rgba(0, 0, 0, 0.2);
            animation: modalFadeIn 0.3s ease;
        }

        @keyframes modalFadeIn {
            from {
                opacity: 0;
                transform: translateY(-20px);
            }
            to {
                opacity: 1;
                transform: translateY(0);
            }
        }

        .modal-header {
            display: flex;
            justify-content: space-between;
            align-items: center;
            margin-bottom: 20px;
            padding-bottom: 15px;
            border-bottom: 1px solid #ddd;
        }

        .modal-title {
            font-size: 1.5rem;
            font-weight: 600;
            color: #2c3e50;
        }

        .close-btn {
            background: none;
            border: none;
            color: #666;
            font-size: 1.5rem;
            cursor: pointer;
            padding: 5px;
            border-radius: 3px;
            transition: all 0.3s ease;
        }

        .close-btn:hover {
            color: #333;
            background-color: #f5f5f5;
            transform: rotate(90deg);
        }

        .form-group {
            margin-bottom: 20px;
        }

        .form-label {
            display: block;
            font-size: 0.9rem;
            font-weight: 600;
            color: #333;
            margin-bottom: 5px;
            text-transform: uppercase;
        }

        .modal-actions {
            display: flex;
            gap: 15px;
            justify-content: flex-end;
            margin-top: 25px;
            padding-top: 20px;
            border-top: 1px solid #ddd;
        }

        .loading {
            display: flex;
            justify-content: center;
            align-items: center;
            height: 200px;
            color: #666;
        }

        .loading i {
            font-size: 2rem;
            animation: spin 1s linear infinite;
        }

        @keyframes spin {
            from { transform: rotate(0deg); }
            to { transform: rotate(360deg); }
        }

        .validation-error-message {
            background-color: #f8d7da;
            border: 1px solid #f5c6cb;
            border-radius: 8px;
            padding: 12px;
            margin: 10px 0;
            color: #721c24;
            grid-column: 1 / -1;
        }

        .alert {
            padding: 12px;
            margin-bottom: 15px;
            border: 1px solid transparent;
            border-radius: 8px;
            grid-column: 1 / -1;
        }

        .alert-success {
            background-color: #d4edda;
            border-color: #c3e6cb;
            color: #155724;
        }

        .alert-danger {
            background-color: #f8d7da;
            border-color: #f5c6cb;
            color: #721c24;
        }

        /* Grid layout adjustments */
        .profile-info-section {
            grid-column: 1 / -1;
            display: grid;
            grid-template-columns: 1fr 1fr;
            gap: 30px;
        }

        .portfolio-upload-section {
            grid-column: 1;
        }

        .pricing-section {
            grid-column: 2;
        }

        /* Responsive adjustments */
        @media (max-width: 1024px) {
            .content-grid {
                grid-template-columns: 1fr;
                gap: 25px;
            }
            
            .profile-info-section {
                grid-template-columns: 1fr;
            }
            
            .portfolio-upload-section,
            .pricing-section {
                grid-column: 1;
            }
        }

        @media (max-width: 768px) {
            .header-name {
                font-size: 2.2rem;
            }

            .header-title {
                font-size: 1.2rem;
            }

            .main-content {
                padding: 40px 0;
            }

            .info-card {
                padding: 20px;
            }

            .gallery-grid {
                grid-template-columns: repeat(auto-fill, minmax(250px, 1fr));
                gap: 20px;
            }

            .upload-area {
                flex-direction: column;
                align-items: stretch;
            }

            .pricing-item {
                flex-direction: column;
                align-items: flex-start;
                gap: 15px;
            }
            
            .pricing-controls {
                width: 100%;
                justify-content: space-between;
            }

            .modal-content {
                padding: 20px;
                max-width: 90%;
            }

            .modal-actions {
                flex-direction: column;
            }

            .category-filter {
                gap: 8px;
            }

            .filter-btn {
                padding: 8px 16px;
                font-size: 0.75rem;
            }
        }

        @media (max-width: 480px) {
            .header-name {
                font-size: 1.8rem;
            }

            .profile-image {
                width: 150px;
                height: 150px;
            }

            .edit-profile-btn {
                width: 35px;
                height: 35px;
            }

            .info-card {
                padding: 15px;
            }

            .section-title {
                font-size: 1.3rem;
            }

            .gallery-grid {
                grid-template-columns: 1fr;
                gap: 15px;
            }

            .modal-content {
                padding: 15px;
                max-width: 95%;
            }
        }
    </style>
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <!-- Header Section -->
    <div class="header-section">
        <div class="container">
            <div class="header-content">
                <div class="profile-image-container">
                    <asp:Image ID="imgProfile" runat="server" CssClass="profile-image" AlternateText="Profile Photo" />
                    <div class="edit-profile-btn" onclick="document.getElementById('<%=fuProfilePicture.ClientID%>').click();">
                        <i class="fas fa-camera"></i>
                    </div>
                </div>
                <h1 class="header-name">
                    <asp:Label ID="lblHeaderName" runat="server" Text=""></asp:Label>
                </h1>
                <p class="header-title">Professional Photographer</p>
                <div class="status-badge" id="statusBadge" runat="server">
                    <i class="fas fa-circle"></i>
                    <asp:Label ID="lblAvailabilityStatus" runat="server" Text=""></asp:Label>
                </div>
                
                <!-- Edit Profile Button in Header -->
                <div class="header-actions">
                    <button type="button" class="edit-profile-header-btn" onclick="openEditProfileModal()">
                        <i class="fas fa-edit"></i>
                        Edit Profile
                    </button>
                </div>
            </div>
        </div>
    </div>

    <!-- Main Content -->
    <div class="main-content">
        <div class="container">
            <!-- Profile Picture Upload (Hidden) -->
            <asp:FileUpload ID="fuProfilePicture" runat="server" style="display: none;" 
                           onchange="uploadProfilePicture();" accept="image/*" />

            <!-- Profile Information Section -->
            <div class="content-grid">
                <!-- About Me Card -->
                <div class="info-card">
                    <h2 class="section-title">
                        <i class="fas fa-user-circle"></i>
                        About Me
                    </h2>
                    <div class="info-grid">
                        <div class="info-item">
                            <div class="info-label">Business Name</div>
                            <div class="info-value">
                                <asp:Label ID="lblBusinessName" runat="server" Text=""></asp:Label>
                            </div>
                        </div>
                        <div class="info-item">
                            <div class="info-label">Full Name</div>
                            <div class="info-value">
                                <asp:Label ID="lblFullName" runat="server" Text=""></asp:Label>
                            </div>
                        </div>
                        <div class="info-item">
                            <div class="info-label">Verification Status</div>
                            <div class="info-value">
                                <asp:Label ID="lblVerificationStatus" runat="server" Text=""></asp:Label>
                            </div>
                        </div>
                    </div>
                    <div class="info-item" style="margin-top: 30px;">
                        <div class="info-label">Professional Bio</div>
                        <div class="info-value bio-text">
                            <asp:Label ID="lblBio" runat="server" Text=""></asp:Label>
                        </div>
                    </div>
                </div>

                <!-- Portfolio Upload Section -->
                <div class="info-card portfolio-upload-section">
                    <h2 class="section-title">
                        <i class="fas fa-plus-circle"></i>
                        Add New Portfolio Image
                    </h2>
                    <div class="upload-area">
                        <asp:FileUpload ID="fuPortfolioImage" runat="server" CssClass="form-control" 
                                       accept="image/*" style="flex: 2;" />
                        <asp:TextBox ID="txtTitle" runat="server" placeholder="Image Title" 
                                    CssClass="form-control" style="flex: 1;" />
                    </div>
                    <asp:TextBox ID="txtDescription" runat="server" TextMode="MultiLine" Rows="3"
                                placeholder="Image Description" CssClass="form-control" />
                    <div class="upload-area">
                        <asp:DropDownList ID="ddlCategory" runat="server" CssClass="form-control" style="flex: 1;">
                            <asp:ListItem Text="Select Category" Value="0" />
                        </asp:DropDownList>
                        <asp:Button ID="btnUploadPortfolio" runat="server" Text="Add to Portfolio" 
                                   OnClick="btnUploadPortfolio_Click" CssClass="btn btn-success" />
                    </div>
                </div>

                <!-- Pricing Management Section -->
                <div class="info-card pricing-section">
                    <h2 class="section-title">
                        <i class="fas fa-dollar-sign"></i>
                        Service Pricing
                    </h2>
                    <div class="pricing-grid">
                        <asp:Repeater ID="rptPricing" runat="server">
                            <ItemTemplate>
                                <div class="pricing-item">
                                    <div class="pricing-category">
                                        <i class="fas fa-camera"></i>
                                        <%# Eval("CategoryName") %>
                                    </div>
                                    <div class="pricing-controls">
                                        <div class="price-display">
                                            <span class="currency">$</span>
                                            <span class="price-value"><%# Eval("Price", "{0:0}") %></span>
                                            <span class="price-unit">per session</span>
                                        </div>
                                        <div class="price-actions">
                                            <button type="button" class="btn btn-sm btn-secondary" 
                                                    onclick="editPrice(<%# Eval("CategoryID") %>, '<%# Eval("CategoryName") %>', <%# Eval("Price") %>)">
                                                <i class="fas fa-edit"></i> Edit
                                            </button>
                                        </div>
                                    </div>
                                </div>
                            </ItemTemplate>
                        </asp:Repeater>
                    </div>
                    
                    <!-- Add New Category Pricing -->
                    <div class="add-pricing-section">
                        <h3>Add Category Pricing</h3>
                        <div class="upload-area">
                            <asp:DropDownList ID="ddlNewPricingCategory" runat="server" CssClass="form-control" style="flex: 1;">
                                <asp:ListItem Text="Select Category" Value="0" />
                            </asp:DropDownList>
                            <asp:TextBox ID="txtPrice" runat="server" placeholder="Price ($)" 
                                        CssClass="form-control" TextMode="Number" style="flex: 1;" />
                            <asp:Button ID="btnAddPricing" runat="server" Text="Add Pricing" 
                                       OnClick="btnAddPricing_Click" CssClass="btn btn-primary" />
                        </div>
                    </div>
                </div>

                <!-- Portfolio Section -->
                <div class="portfolio-section">
                    <h2 class="section-title">
                        <i class="fas fa-camera"></i>
                        My Portfolio
                    </h2>
                    
                    <!-- Category Filter -->
                    <div class="category-filter">
                        <asp:Repeater ID="rptCategories" runat="server">
                            <ItemTemplate>
                                <button type="button" class="filter-btn" onclick="filterGallery('<%# Eval("CategoryID") %>')">
                                    <%# Eval("CategoryName") %>
                                </button>
                            </ItemTemplate>
                        </asp:Repeater>
                        <button type="button" class="filter-btn active" onclick="filterGallery('all')">All</button>
                    </div>

                    <!-- Gallery Grid -->
                    <div class="gallery-grid">
                        <asp:Repeater ID="rptPortfolioImages" runat="server">
                            <ItemTemplate>
                                <div class="gallery-item" data-category="<%# Eval("CategoryID") %>" data-image-id="<%# Eval("ImageID") %>">
                                    <img src="<%# Eval("ImagePath") %>" alt="<%# Eval("Title") %>" class="gallery-image" />
                                    <div class="gallery-actions">
                                        <button type="button" class="action-btn edit-btn" 
                                                onclick="openEditModal(<%# Eval("ImageID") %>, '<%# Eval("Title") %>', '<%# Eval("Description") %>', '<%# Eval("CategoryID") %>')">
                                            <i class="fas fa-edit"></i>
                                        </button>
                                        <button type="button" class="action-btn delete-btn" onclick="deleteImage(<%# Eval("ImageID") %>)">
                                            <i class="fas fa-trash"></i>
                                        </button>
                                    </div>
                                    <div class="gallery-overlay">
                                        <div class="gallery-title"><%# Eval("Title") %></div>
                                        <div class="gallery-description"><%# Eval("Description") %></div>
                                    </div>
                                </div>
                            </ItemTemplate>
                        </asp:Repeater>
                    </div>

                    <asp:Panel ID="pnlNoImages" runat="server" Visible="false" CssClass="no-images-message">
                        <i class="fas fa-image" style="font-size: 3rem; margin-bottom: 20px; display: block; opacity: 0.3;"></i>
                        <p>No portfolio images found. Start building your portfolio by uploading your best work!</p>
                    </asp:Panel>
                </div>
            </div>
        </div>
    </div>

    <!-- Edit Profile Modal -->
    <div id="editProfileModal" class="modal-overlay">
        <div class="modal-content">
            <div class="modal-header">
                <h2 class="modal-title">
                    <i class="fas fa-user-edit"></i>
                    Edit Profile Information
                </h2>
                <button type="button" class="close-btn" onclick="closeEditProfileModal()">
                    <i class="fas fa-times"></i>
                </button>
            </div>
            
            <div class="form-group">
                <label class="form-label">Business Name</label>
                <asp:TextBox ID="txtEditBusinessName" runat="server" CssClass="form-control" placeholder="Enter your business name" />
            </div>
            
            <div class="form-group">
                <label class="form-label">Full Name</label>
                <asp:TextBox ID="txtEditFullName" runat="server" CssClass="form-control" placeholder="Enter your full name" />
            </div>
            
            <div class="form-group">
                <label class="form-label">Email Address</label>
                <asp:TextBox ID="txtEditEmail" runat="server" CssClass="form-control" placeholder="Enter your email address" TextMode="Email" />
            </div>
            
            <div class="form-group">
                <label class="form-label">Phone Number</label>
                <asp:TextBox ID="txtEditPhone" runat="server" CssClass="form-control" placeholder="Enter your phone number" />
            </div>
            
            <div class="form-group">
                <label class="form-label">Location</label>
                <asp:TextBox ID="txtEditLocation" runat="server" CssClass="form-control" placeholder="Enter your location/city" />
            </div>
            
            <div class="form-group">
                <label class="form-label">Professional Bio</label>
                <asp:TextBox ID="txtEditBio" runat="server" TextMode="MultiLine" Rows="5" CssClass="form-control" 
                           placeholder="Tell clients about yourself, your experience, and your photography style..." />
            </div>
            
            <div class="form-group">
                <label class="form-label">Availability Status</label>
                <asp:DropDownList ID="ddlEditAvailability" runat="server" CssClass="form-control">
                    <asp:ListItem Text="Available for bookings" Value="Available" />
                    <asp:ListItem Text="Currently busy" Value="Busy" />
                    <asp:ListItem Text="Unavailable" Value="Unavailable" />
                </asp:DropDownList>
            </div>
            
            <div class="form-group">
                <label class="form-label">Website/Portfolio URL</label>
                <asp:TextBox ID="txtEditWebsite" runat="server" CssClass="form-control" placeholder="https://yourwebsite.com" />
            </div>
            
            <div class="form-group">
                <label class="form-label">Social Media Links</label>
                <asp:TextBox ID="txtEditInstagram" runat="server" CssClass="form-control" placeholder="Instagram URL" style="margin-bottom: 10px;" />
                <asp:TextBox ID="txtEditFacebook" runat="server" CssClass="form-control" placeholder="Facebook URL" />
            </div>
            
            <div class="modal-actions">
                <button type="button" class="btn btn-secondary" onclick="closeEditProfileModal()">
                    <i class="fas fa-times"></i>
                    Cancel
                </button>
                <asp:Button ID="btnSaveProfile" runat="server" Text="Save Changes" OnClick="btnSaveProfile_Click" 
                           CssClass="btn btn-primary" OnClientClick="return validateProfileForm();" />
            </div>
        </div>
    </div>

    <!-- Edit Image Modal -->
    <div id="editModal" class="modal-overlay">
        <div class="modal-content">
            <div class="modal-header">
                <h2 class="modal-title">
                    <i class="fas fa-edit"></i>
                    Edit Portfolio Image
                </h2>
                <button type="button" class="close-btn" onclick="closeEditModal()">
                    <i class="fas fa-times"></i>
                </button>
            </div>
            
            <div class="form-group">
                <label class="form-label">Image Title</label>
                <input type="text" id="editTitle" class="form-control" placeholder="Enter image title" />
            </div>
            
            <div class="form-group">
                <label class="form-label">Description</label>
                <textarea id="editDescription" class="form-control" rows="4" placeholder="Enter image description"></textarea>
            </div>
            
            <div class="form-group">
                <label class="form-label">Category</label>
                <select id="editCategory" class="form-control">
                    <asp:Repeater ID="rptEditCategories" runat="server">
                        <ItemTemplate>
                            <option value="<%# Eval("CategoryID") %>"><%# Eval("CategoryName") %></option>
                        </ItemTemplate>
                    </asp:Repeater>
                </select>
            </div>
            
            <div class="modal-actions">
                <button type="button" class="btn btn-secondary" onclick="closeEditModal()">
                    <i class="fas fa-times"></i>
                    Cancel
                </button>
                <button type="button" class="btn btn-primary" onclick="saveImageEdit()">
                    <i class="fas fa-save"></i>
                    Save Changes
                </button>
            </div>
        </div>
    </div>

    <!-- Hidden fields for operations -->
    <asp:HiddenField ID="hdnOperation" runat="server" />
    <asp:HiddenField ID="hdnImageID" runat="server" />
    <asp:HiddenField ID="hdnCategoryID" runat="server" />
    <asp:HiddenField ID="hdnEditTitle" runat="server" />
    <asp:HiddenField ID="hdnEditDescription" runat="server" />
    <asp:HiddenField ID="hdnEditCategoryID" runat="server" />

    <script>
        // Edit Profile Modal Functions
        function openEditProfileModal() {
            // Populate the modal with current values from the page
            var businessName = document.getElementById('<%= lblBusinessName.ClientID %>').innerText;
            var fullName = document.getElementById('<%= lblFullName.ClientID %>').innerText;
            var bio = document.getElementById('<%= lblBio.ClientID %>').innerText;
            var availability = document.getElementById('<%= lblAvailabilityStatus.ClientID %>').innerText;

            // Set values in the modal form
            document.getElementById('<%= txtEditBusinessName.ClientID %>').value = businessName;
            document.getElementById('<%= txtEditFullName.ClientID %>').value = fullName;
            document.getElementById('<%= txtEditBio.ClientID %>').value = bio;

            // Set availability dropdown
            var availabilityDropdown = document.getElementById('<%= ddlEditAvailability.ClientID %>');
            for (var i = 0; i < availabilityDropdown.options.length; i++) {
                if (availabilityDropdown.options[i].text.toLowerCase().includes(availability.toLowerCase())) {
                    availabilityDropdown.selectedIndex = i;
                    break;
                }
            }

            // Show the modal
            document.getElementById('editProfileModal').classList.add('active');
            document.body.style.overflow = 'hidden';
        }

        function closeEditProfileModal() {
            document.getElementById('editProfileModal').classList.remove('active');
            document.body.style.overflow = 'auto';
        }

        function validateProfileForm() {
            var businessName = document.getElementById('<%= txtEditBusinessName.ClientID %>').value.trim();
            var fullName = document.getElementById('<%= txtEditFullName.ClientID %>').value.trim();
            var email = document.getElementById('<%= txtEditEmail.ClientID %>').value.trim();

            if (businessName === '') {
                alert('Please enter your business name.');
                return false;
            }

            if (fullName === '') {
                alert('Please enter your full name.');
                return false;
            }

            if (email !== '' && !isValidEmail(email)) {
                alert('Please enter a valid email address.');
                return false;
            }

            return true;
        }

        function isValidEmail(email) {
            var emailRegex = /^[^\s@]+@[^\s@]+\.[^\s@]+$/;
            return emailRegex.test(email);
        }

        // Gallery Filter Functions
        function filterGallery(categoryId) {
            var galleryItems = document.querySelectorAll('.gallery-item');
            var filterButtons = document.querySelectorAll('.filter-btn');

            // Update active button
            filterButtons.forEach(function(btn) {
                btn.classList.remove('active');
            });
            event.target.classList.add('active');

            // Filter gallery items
            galleryItems.forEach(function(item) {
                if (categoryId === 'all' || item.getAttribute('data-category') === categoryId) {
                    item.style.display = 'block';
                    setTimeout(function() {
                        item.style.opacity = '1';
                        item.style.transform = 'translateY(0)';
                    }, 50);
                } else {
                    item.style.opacity = '0';
                    item.style.transform = 'translateY(20px)';
                    setTimeout(function() {
                        item.style.display = 'none';
                    }, 300);
                }
            });
        }

        // Portfolio Image Edit Functions
        var currentEditImageId = null;

        function openEditModal(imageId, title, description, categoryId) {
            currentEditImageId = imageId;
            
            document.getElementById('editTitle').value = title;
            document.getElementById('editDescription').value = description;
            document.getElementById('editCategory').value = categoryId;
            
            document.getElementById('editModal').classList.add('active');
            document.body.style.overflow = 'hidden';
        }

        function closeEditModal() {
            document.getElementById('editModal').classList.remove('active');
            document.body.style.overflow = 'auto';
            currentEditImageId = null;
        }

        function saveImageEdit() {
            if (!currentEditImageId) return;

            var title = document.getElementById('editTitle').value.trim();
            var description = document.getElementById('editDescription').value.trim();
            var categoryId = document.getElementById('editCategory').value;

            if (!title) {
                alert('Please enter a title for the image.');
                return;
            }

            if (!categoryId || categoryId === '0') {
                alert('Please select a category.');
                return;
            }

            // Set hidden fields
            document.getElementById('<%= hdnOperation.ClientID %>').value = 'EDIT_IMAGE';
            document.getElementById('<%= hdnImageID.ClientID %>').value = currentEditImageId;
            document.getElementById('<%= hdnEditTitle.ClientID %>').value = title;
            document.getElementById('<%= hdnEditDescription.ClientID %>').value = description;
            document.getElementById('<%= hdnEditCategoryID.ClientID %>').value = categoryId;

            // Submit form
            __doPostBack('<%= Page.ClientID %>', 'EDIT_IMAGE');
        }

        function deleteImage(imageId) {
            if (confirm('Are you sure you want to delete this image from your portfolio?')) {
                document.getElementById('<%= hdnOperation.ClientID %>').value = 'DELETE_IMAGE';
                document.getElementById('<%= hdnImageID.ClientID %>').value = imageId;
                __doPostBack('<%= Page.ClientID %>', 'DELETE_IMAGE');
            }
        }

        function editPrice(categoryId, categoryName, currentPrice) {
            var newPrice = prompt('Enter new price for ' + categoryName + ':', currentPrice);
            
            if (newPrice !== null && newPrice.trim() !== '') {
                var price = parseFloat(newPrice);
                if (isNaN(price) || price < 0) {
                    alert('Please enter a valid price.');
                    return;
                }
                
                document.getElementById('<%= hdnOperation.ClientID %>').value = 'EDIT_PRICE';
                document.getElementById('<%= hdnCategoryID.ClientID %>').value = categoryId;
                document.getElementById('<%= txtPrice.ClientID %>').value = price;
                __doPostBack('<%= Page.ClientID %>', 'EDIT_PRICE');
            }
        }

        function uploadProfilePicture() {
            var fileInput = document.getElementById('<%= fuProfilePicture.ClientID %>');
            if (fileInput.files && fileInput.files.length > 0) {
                var file = fileInput.files[0];
                
                // Validate file type
                if (!file.type.match('image.*')) {
                    alert('Please select an image file.');
                    fileInput.value = '';
                    return;
                }
                
                // Validate file size (5MB)
                if (file.size > 5242880) {
                    alert('File size must be less than 5MB.');
                    fileInput.value = '';
                    return;
                }
                
                // Submit form for profile picture upload
                document.getElementById('<%= hdnOperation.ClientID %>').value = 'UPLOAD_PROFILE_PICTURE';
                __doPostBack('<%= Page.ClientID %>', 'UPLOAD_PROFILE_PICTURE');
            }
        }

        // Portfolio validation functions
        function validatePortfolioUpload() {
            clearErrorMessages();

            var fileUpload = document.getElementById('<%= fuPortfolioImage.ClientID %>');
            var categoryDropdown = document.getElementById('<%= ddlCategory.ClientID %>');
            var titleInput = document.getElementById('<%= txtTitle.ClientID %>');

            var isValid = true;
            var errorMessages = [];

            // Validate file upload
            if (!fileUpload.files || fileUpload.files.length === 0) {
                errorMessages.push('Please select an image file to upload');
                highlightError(fileUpload);
                isValid = false;
            } else {
                var file = fileUpload.files[0];
                var fileName = file.name.toLowerCase();
                var fileSize = file.size;

                var allowedExtensions = ['.jpg', '.jpeg', '.png', '.gif'];
                var hasValidExtension = allowedExtensions.some(function (ext) {
                    return fileName.endsWith(ext);
                });

                if (!hasValidExtension) {
                    errorMessages.push('Please select a valid image file (JPG, JPEG, PNG, GIF)');
                    highlightError(fileUpload);
                    isValid = false;
                }

                if (fileSize > 10485760) {
                    errorMessages.push('File size must be less than 10MB');
                    highlightError(fileUpload);
                    isValid = false;
                }
            }

            // Validate category selection
            if (!categoryDropdown || categoryDropdown.value === '0' || categoryDropdown.value === '') {
                errorMessages.push('Please select a category');
                highlightError(categoryDropdown);
                isValid = false;
            }

            if (!isValid) {
                displayErrorMessages(errorMessages);
                return false;
            }

            return validateCategoryExists();
        }

        function validateCategoryExists() {
            var categoryDropdown = document.getElementById('<%= ddlCategory.ClientID %>');

            if (!categoryDropdown) {
                alert('Category dropdown not found. Please refresh the page.');
                return false;
            }

            if (categoryDropdown.options.length <= 1) {
                alert('Categories are not loaded. Please refresh the page and try again.');
                return false;
            }

            if (categoryDropdown.value === '0' || categoryDropdown.value === '') {
                alert('Please select a category from the dropdown');
                categoryDropdown.focus();
                return false;
            }

            return true;
        }

        function validatePricing() {
            var categoryDropdown = document.getElementById('<%= ddlNewPricingCategory.ClientID %>');
            var priceInput = document.getElementById('<%= txtPrice.ClientID %>');
            
            if (!categoryDropdown || categoryDropdown.value === '0') {
                alert('Please select a category for pricing');
                if (categoryDropdown) categoryDropdown.focus();
                return false;
            }
            
            if (!priceInput || priceInput.value.trim() === '') {
                alert('Please enter a price');
                if (priceInput) priceInput.focus();
                return false;
            }
            
            var price = parseFloat(priceInput.value);
            if (isNaN(price) || price < 0) {
                alert('Please enter a valid price (must be 0 or greater)');
                priceInput.focus();
                return false;
            }
            
            return true;
        }

        function highlightError(element) {
            if (element) {
                element.style.borderColor = '#dc3545';
                element.style.boxShadow = '0 0 0 0.2rem rgba(220, 53, 69, 0.25)';
            }
        }

        function clearErrorMessages() {
            var inputs = document.querySelectorAll('input, select');
            inputs.forEach(function (input) {
                input.style.borderColor = '';
                input.style.boxShadow = '';
            });

            var existingErrors = document.querySelectorAll('.validation-error-message');
            existingErrors.forEach(function (error) {
                error.remove();
            });
        }

        function displayErrorMessages(messages) {
            var errorDiv = document.createElement('div');
            errorDiv.className = 'validation-error-message alert alert-danger';
            errorDiv.style.marginTop = '10px';

            var errorHtml = '<strong>Please correct the following errors:</strong><ul>';
            messages.forEach(function (message) {
                errorHtml += '<li>' + message + '</li>';
            });
            errorHtml += '</ul>';

            errorDiv.innerHTML = errorHtml;

            var uploadButton = document.getElementById('<%= btnUploadPortfolio.ClientID %>');
            if (uploadButton && uploadButton.parentNode) {
                uploadButton.parentNode.insertBefore(errorDiv, uploadButton);
            }
        }

        // Close modals when clicking outside
        window.onclick = function(event) {
            var editProfileModal = document.getElementById('editProfileModal');
            var editImageModal = document.getElementById('editModal');
            
            if (event.target === editProfileModal) {
                closeEditProfileModal();
            } else if (event.target === editImageModal) {
                closeEditModal();
            }
        }

        // Keyboard navigation
        document.addEventListener('keydown', function(e) {
            if (e.key === 'Escape') {
                if (document.getElementById('editProfileModal').classList.contains('active')) {
                    closeEditProfileModal();
                }
                if (document.getElementById('editModal').classList.contains('active')) {
                    closeEditModal();
                }
            }
        });

        // Event listeners
        document.addEventListener('DOMContentLoaded', function() {
            // Add validation to upload button
            var uploadButton = document.getElementById('<%= btnUploadPortfolio.ClientID %>');
            if (uploadButton) {
                uploadButton.addEventListener('click', function(e) {
                    if (!validatePortfolioUpload()) {
                        e.preventDefault();
                        return false;
                    }
                });
            }
            
            // Add validation to pricing button
            var pricingButton = document.getElementById('<%= btnAddPricing.ClientID %>');
            if (pricingButton) {
                pricingButton.addEventListener('click', function(e) {
                    if (!validatePricing()) {
                        e.preventDefault();
                        return false;
                    }
                });
            }
            
            // Clear error highlighting when user starts typing/selecting
            var categoryDropdown = document.getElementById('<%= ddlCategory.ClientID %>');
            if (categoryDropdown) {
                categoryDropdown.addEventListener('change', function() {
                    clearErrorMessages();
                });
            }
            
            var fileUpload = document.getElementById('<%= fuPortfolioImage.ClientID %>');
            if (fileUpload) {
                fileUpload.addEventListener('change', function () {
                    clearErrorMessages();
                });
            }
        });
    </script>
</asp:Content>