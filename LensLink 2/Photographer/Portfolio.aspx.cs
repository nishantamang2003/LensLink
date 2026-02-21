using System;
using System.Data;
using System.Data.SqlClient;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.IO;
using System.Linq;

namespace LensLink_2.Photographer
{
    public partial class Portfolio : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            try
            {
                if (!IsPostBack)
                {
                    EnsureCategoriesExist();
                    LoadPhotographerProfile();
                    LoadCategoryDropdown();
                    LoadPricingCategoryDropdown();
                    LoadEditCategoryDropdown();
                    LoadPortfolioImages();
                    LoadCategories();
                    LoadPricingData();
                }
                else
                {
                    // Handle postback operations
                    string operation = hdnOperation.Value;
                    System.Diagnostics.Debug.WriteLine("Postback operation: " + operation);

                    switch (operation)
                    {
                        case "uploadProfile":
                            UploadProfilePicture();
                            break;
                        case "editImage":
                            EditPortfolioImage();
                            break;
                        case "deleteImage":
                            DeletePortfolioImage();
                            break;
                        case "editPrice":
                            EditCategoryPrice();
                            break;
                    }
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine("Page_Load error: " + ex.Message);
                ClientScript.RegisterStartupScript(this.GetType(), "error", "console.error('Page Load Error: " + ex.Message + "');", true);
            }
        }

        private void EnsureCategoriesExist()
        {
            try
            {
                string connectionString = System.Configuration.ConfigurationManager.ConnectionStrings["LensLinkConnection"].ConnectionString;

                string[] categories = {
                    "Wedding Photography",
                    "Engagement & Pre-Wedding Shoots",
                    "Birthday Parties",
                    "Corporate Events & Conferences",
                    "Concerts & Festivals",
                    "Individual Portraits",
                    "Family Portraits",
                    "Couple Photoshoots",
                    "Maternity Shoots",
                    "Baby & Newborn Photography",
                    "Product Photography",
                    "Food Photography",
                    "Real Estate & Architecture Photography",
                    "Fashion Photography",
                    "Brand & Advertising Shoots",
                    "Travel & Adventure Photography",
                    "Street Photography",
                    "Cultural & Traditional Shoots",
                    "Wildlife Photography",
                    "Sports Photography",
                    "Drone & Aerial Photography",
                    "Underwater Photography",
                    "Fine Art Photography"
                };

                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();

                    // First check if any categories exist
                    string countQuery = "SELECT COUNT(*) FROM Categories";
                    using (SqlCommand countCmd = new SqlCommand(countQuery, conn))
                    {
                        int totalCount = (int)countCmd.ExecuteScalar();
                        System.Diagnostics.Debug.WriteLine("Total categories in database: " + totalCount);
                    }

                    foreach (string category in categories)
                    {
                        string checkQuery = "SELECT COUNT(*) FROM Categories WHERE CategoryName = @CategoryName";
                        using (SqlCommand checkCmd = new SqlCommand(checkQuery, conn))
                        {
                            checkCmd.Parameters.AddWithValue("@CategoryName", category);
                            int count = (int)checkCmd.ExecuteScalar();

                            if (count == 0)
                            {
                                // Modified INSERT query to match your database schema
                                string insertQuery = @"INSERT INTO Categories (CategoryName, Description, IsActive, DisplayOrder) 
                                                     VALUES (@CategoryName, @Description, 1, @DisplayOrder)";
                                using (SqlCommand insertCmd = new SqlCommand(insertQuery, conn))
                                {
                                    insertCmd.Parameters.AddWithValue("@CategoryName", category);
                                    insertCmd.Parameters.AddWithValue("@Description", GetCategoryDescription(category));
                                    insertCmd.Parameters.AddWithValue("@DisplayOrder", Array.IndexOf(categories, category) + 1);
                                    insertCmd.ExecuteNonQuery();
                                }
                                System.Diagnostics.Debug.WriteLine("Category created: " + category);
                            }
                        }
                    }

                    // Ensure all categories are active
                    string updateQuery = "UPDATE Categories SET IsActive = 1";
                    using (SqlCommand updateCmd = new SqlCommand(updateQuery, conn))
                    {
                        updateCmd.ExecuteNonQuery();
                    }

                    // Final verification
                    string verifyQuery = "SELECT COUNT(*) FROM Categories WHERE IsActive = 1";
                    using (SqlCommand verifyCmd = new SqlCommand(verifyQuery, conn))
                    {
                        int activeCount = (int)verifyCmd.ExecuteScalar();
                        System.Diagnostics.Debug.WriteLine("Active categories after ensure: " + activeCount);
                    }
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine("Error ensuring categories exist: " + ex.Message);
                throw; // Re-throw to see the actual error
            }
        }

        private string GetCategoryDescription(string categoryName)
        {
            switch (categoryName.ToLower())
            {
                case "wedding photography":
                    return "Beautiful wedding day photography capturing your most precious moments";
                case "engagement & pre-wedding shoots":
                    return "Romantic engagement and pre-wedding photography sessions";
                case "birthday parties":
                    return "Fun and memorable birthday celebration photography";
                case "corporate events & conferences":
                    return "Professional corporate event documentation";
                case "concerts & festivals":
                    return "Dynamic live music and festival photography";
                case "individual portraits":
                    return "Professional headshots and individual portrait sessions";
                case "family portraits":
                    return "Beautiful family photography sessions";
                case "couple photoshoots":
                    return "Romantic couple photography sessions";
                case "maternity shoots":
                    return "Beautiful maternity and pregnancy photography";
                case "baby & newborn photography":
                    return "Gentle and safe newborn photography";
                case "product photography":
                    return "High-quality commercial product photography";
                case "food photography":
                    return "Appetizing food and culinary photography";
                case "real estate & architecture photography":
                    return "Professional property and architectural photography";
                case "fashion photography":
                    return "Stylish fashion and modeling photography";
                case "brand & advertising shoots":
                    return "Creative commercial and advertising photography";
                case "travel & adventure photography":
                    return "Stunning travel and adventure photography";
                case "street photography":
                    return "Candid street and urban photography";
                case "cultural & traditional shoots":
                    return "Cultural events and traditional ceremony photography";
                case "wildlife photography":
                    return "Natural wildlife and nature photography";
                case "sports photography":
                    return "Dynamic sports and action photography";
                case "drone & aerial photography":
                    return "Spectacular aerial and drone photography";
                case "underwater photography":
                    return "Unique underwater photography experiences";
                case "fine art photography":
                    return "Artistic and creative fine art photography";
                default:
                    return "Professional photography services";
            }
        }
        protected void btnSaveProfile_Click(object sender, EventArgs e)
        {
            try
            {
                int userID = Login.GetCurrentUserID();
                if (userID == 0)
                {
                    Response.Redirect("~/User/Index.aspx");
                    return;
                }

                // You'll need to add the actual form fields and update logic here
                // This is a basic template - adjust based on your actual form fields

                string connectionString = System.Configuration.ConfigurationManager.ConnectionStrings["LensLinkConnection"].ConnectionString;

                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();

                    // Example update query - modify based on your actual form fields
                    string updateQuery = @"
                UPDATE PhotographerProfiles 
                SET UpdatedAt = @UpdatedAt
                WHERE UserID = @UserID";

                    using (SqlCommand cmd = new SqlCommand(updateQuery, conn))
                    {
                        cmd.Parameters.AddWithValue("@UpdatedAt", DateTime.Now);
                        cmd.Parameters.AddWithValue("@UserID", userID);

                        int rowsAffected = cmd.ExecuteNonQuery();

                        if (rowsAffected > 0)
                        {
                            LoadPhotographerProfile(); // Refresh the profile data
                            ClientScript.RegisterStartupScript(this.GetType(), "alert", "alert('Profile updated successfully!');", true);
                        }
                        else
                        {
                            ClientScript.RegisterStartupScript(this.GetType(), "alert", "alert('No changes were made to your profile.');", true);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine("Error in btnSaveProfile_Click: " + ex.Message);
                ClientScript.RegisterStartupScript(this.GetType(), "alert", "alert('Error updating profile: " + ex.Message + "');", true);
            }
        }
        private void LoadPhotographerProfile()
        {
            try
            {
                int userID = Login.GetCurrentUserID();
                if (userID == 0)
                {
                    Response.Redirect("~/User/Index.aspx");
                    return;
                }

                string connectionString = System.Configuration.ConfigurationManager.ConnectionStrings["LensLinkConnection"].ConnectionString;

                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();

                    string query = @"
                SELECT 
                    pp.FirstName,
                    pp.LastName,
                    pp.BusinessName,
                    pp.Bio,
                    pp.IsVerified,
                    pp.VerificationDate,
                    pp.AvailabilityStatus,
                    u.ProfilePicture,
                    u.Email
                FROM PhotographerProfiles pp
                INNER JOIN Users u ON pp.UserID = u.UserID
                WHERE pp.UserID = @UserID";

                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@UserID", userID);

                        using (SqlDataReader reader = cmd.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                string firstName = reader["FirstName"]?.ToString() ?? "";
                                string lastName = reader["LastName"]?.ToString() ?? "";
                                string fullName = (firstName + " " + lastName).Trim();

                                string businessName = reader["BusinessName"]?.ToString() ?? "";
                                if (!string.IsNullOrEmpty(businessName))
                                {
                                    lblHeaderName.Text = businessName;
                                    lblBusinessName.Text = businessName;
                                }
                                else
                                {
                                    lblHeaderName.Text = fullName;
                                    lblBusinessName.Text = "Not specified";
                                }

                                lblFullName.Text = string.IsNullOrEmpty(fullName) ? "Not specified" : fullName;
                                lblBio.Text = string.IsNullOrEmpty(reader["Bio"]?.ToString())
                                    ? "Professional photographer dedicated to capturing your most precious moments with creativity and precision."
                                    : reader["Bio"].ToString();

                                // Email handling removed - add back if you have the controls
                                // string email = reader["Email"]?.ToString() ?? "";
                                // if you have email controls, uncomment and use them here

                                bool isVerified = reader["IsVerified"] != DBNull.Value && Convert.ToBoolean(reader["IsVerified"]);
                                if (isVerified)
                                {
                                    DateTime? verificationDate = reader["VerificationDate"] as DateTime?;
                                    lblVerificationStatus.Text = verificationDate.HasValue
                                        ? "✓ Verified (" + verificationDate.Value.ToString("MMM yyyy") + ")"
                                        : "✓ Verified";
                                }
                                else
                                {
                                    lblVerificationStatus.Text = "⏳ Pending Verification";
                                }

                                string availabilityStatus = reader["AvailabilityStatus"]?.ToString() ?? "Available";
                                lblAvailabilityStatus.Text = availabilityStatus;

                                if (availabilityStatus.ToLower().Contains("available") && !availabilityStatus.ToLower().Contains("not"))
                                {
                                    statusBadge.Attributes["class"] = "status-badge status-available";
                                }
                                else
                                {
                                    statusBadge.Attributes["class"] = "status-badge status-busy";
                                }

                                string profilePic = reader["ProfilePicture"]?.ToString();
                                if (!string.IsNullOrEmpty(profilePic))
                                {
                                    imgProfile.ImageUrl = profilePic;
                                }
                                else
                                {
                                    imgProfile.ImageUrl = "~/assets/images/default-profile.png";
                                }
                            }
                            else
                            {
                                Response.Redirect("~/Photographer/CreateProfile.aspx");
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine("Error loading photographer profile: " + ex.Message);
                lblHeaderName.Text = "Error Loading Profile";
                lblBio.Text = "We're having trouble loading your profile information. Please try refreshing the page.";
            }
        }

        private void LoadPortfolioImages()
        {
            try
            {
                int userID = Login.GetCurrentUserID();
                if (userID == 0) return;

                string connectionString = System.Configuration.ConfigurationManager.ConnectionStrings["LensLinkConnection"].ConnectionString;

                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();

                    string query = @"
                        SELECT 
                            pi.ImageID,
                            pi.ImagePath,
                            pi.ThumbnailPath,
                            pi.Title,
                            pi.Description,
                            pi.CategoryID,
                            pi.DisplayOrder,
                            pi.ViewCount,
                            c.CategoryName
                        FROM PortfolioImages pi
                        INNER JOIN PhotographerProfiles pp ON pi.PhotographerID = pp.PhotographerID
                        LEFT JOIN Categories c ON pi.CategoryID = c.CategoryID
                        WHERE pp.UserID = @UserID 
                            AND pi.IsVisible = 1
                        ORDER BY 
                            COALESCE(pi.DisplayOrder, 999), 
                            pi.UploadedAt DESC";

                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@UserID", userID);

                        using (SqlDataReader reader = cmd.ExecuteReader())
                        {
                            DataTable dt = new DataTable();
                            dt.Load(reader);

                            System.Diagnostics.Debug.WriteLine("Loaded " + dt.Rows.Count + " portfolio images");

                            if (dt.Rows.Count > 0)
                            {
                                rptPortfolioImages.DataSource = dt;
                                rptPortfolioImages.DataBind();
                                pnlNoImages.Visible = false;
                            }
                            else
                            {
                                pnlNoImages.Visible = true;
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine("Error loading portfolio images: " + ex.Message);
                pnlNoImages.Visible = true;
            }
        }

        private void LoadCategories()
        {
            try
            {
                int userID = Login.GetCurrentUserID();
                if (userID == 0) return;

                string connectionString = System.Configuration.ConfigurationManager.ConnectionStrings["LensLinkConnection"].ConnectionString;

                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();

                    string query = @"
                        SELECT DISTINCT 
                            c.CategoryID,
                            c.CategoryName,
                            COUNT(pi.ImageID) as ImageCount
                        FROM Categories c
                        INNER JOIN PortfolioImages pi ON c.CategoryID = pi.CategoryID
                        INNER JOIN PhotographerProfiles pp ON pi.PhotographerID = pp.PhotographerID
                        WHERE pp.UserID = @UserID 
                            AND pi.IsVisible = 1
                        GROUP BY c.CategoryID, c.CategoryName
                        ORDER BY c.CategoryName";

                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@UserID", userID);

                        using (SqlDataReader reader = cmd.ExecuteReader())
                        {
                            DataTable dt = new DataTable();
                            dt.Load(reader);

                            System.Diagnostics.Debug.WriteLine("Loaded " + dt.Rows.Count + " categories with images");

                            if (dt.Rows.Count > 0)
                            {
                                rptCategories.DataSource = dt;
                                rptCategories.DataBind();
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine("Error loading categories: " + ex.Message);
            }
        }

        private void LoadPricingData()
        {
            try
            {
                int userID = Login.GetCurrentUserID();
                if (userID == 0) return;

                string connectionString = System.Configuration.ConfigurationManager.ConnectionStrings["LensLinkConnection"].ConnectionString;

                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();

                    // Get photographer ID first
                    string getPhotographerIdQuery = "SELECT PhotographerID FROM PhotographerProfiles WHERE UserID = @UserID";
                    int photographerID = 0;

                    using (SqlCommand cmd = new SqlCommand(getPhotographerIdQuery, conn))
                    {
                        cmd.Parameters.AddWithValue("@UserID", userID);
                        object result = cmd.ExecuteScalar();
                        if (result != null)
                        {
                            photographerID = Convert.ToInt32(result);
                        }
                    }

                    if (photographerID > 0)
                    {
                        string query = @"
                            SELECT 
                                c.CategoryID,
                                c.CategoryName,
                                sp.Price
                            FROM Categories c
                            INNER JOIN ServicePricing sp ON c.CategoryID = sp.CategoryID
                            WHERE sp.PhotographerID = @PhotographerID 
                                AND sp.Price > 0
                            ORDER BY c.CategoryName";

                        using (SqlCommand cmd = new SqlCommand(query, conn))
                        {
                            cmd.Parameters.AddWithValue("@PhotographerID", photographerID);

                            using (SqlDataReader reader = cmd.ExecuteReader())
                            {
                                DataTable dt = new DataTable();
                                dt.Load(reader);

                                System.Diagnostics.Debug.WriteLine("Loaded " + dt.Rows.Count + " pricing entries");

                                rptPricing.DataSource = dt;
                                rptPricing.DataBind();
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine("Error loading pricing data: " + ex.Message);
            }
        }

        private void LoadPricingCategoryDropdown()
        {
            try
            {
                string connectionString = System.Configuration.ConfigurationManager.ConnectionStrings["LensLinkConnection"].ConnectionString;

                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();

                    // Debug: Check if categories exist
                    string countQuery = "SELECT COUNT(*) FROM Categories WHERE IsActive = 1";
                    using (SqlCommand countCmd = new SqlCommand(countQuery, conn))
                    {
                        int totalCategories = (int)countCmd.ExecuteScalar();
                        System.Diagnostics.Debug.WriteLine("Total active categories for pricing dropdown: " + totalCategories);

                        if (totalCategories == 0)
                        {
                            System.Diagnostics.Debug.WriteLine("WARNING: No active categories found!");
                            return;
                        }
                    }

                    string query = "SELECT CategoryID, CategoryName FROM Categories WHERE IsActive = 1 ORDER BY COALESCE(DisplayOrder, 999), CategoryName";

                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        using (SqlDataReader reader = cmd.ExecuteReader())
                        {
                            ddlNewPricingCategory.Items.Clear();
                            ddlNewPricingCategory.Items.Add(new ListItem("Select Category", "0"));

                            int itemCount = 0;
                            while (reader.Read())
                            {
                                string categoryName = reader["CategoryName"].ToString();
                                string categoryID = reader["CategoryID"].ToString();

                                ddlNewPricingCategory.Items.Add(new ListItem(categoryName, categoryID));
                                itemCount++;

                                System.Diagnostics.Debug.WriteLine("Added to pricing dropdown: " + categoryName + " (ID: " + categoryID + ")");
                            }

                            System.Diagnostics.Debug.WriteLine("Pricing dropdown loaded with " + itemCount + " categories (plus default)");
                            System.Diagnostics.Debug.WriteLine("Pricing dropdown total items: " + ddlNewPricingCategory.Items.Count);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine("Error loading pricing category dropdown: " + ex.Message);
                // Add error option
                if (ddlNewPricingCategory.Items.Count == 0)
                {
                    ddlNewPricingCategory.Items.Add(new ListItem("Error loading categories - Please refresh", "0"));
                }
            }
        }

        private void LoadCategoryDropdown()
        {
            try
            {
                string connectionString = System.Configuration.ConfigurationManager.ConnectionStrings["LensLinkConnection"].ConnectionString;

                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();

                    // Debug: Check if categories exist
                    string countQuery = "SELECT COUNT(*) FROM Categories WHERE IsActive = 1";
                    using (SqlCommand countCmd = new SqlCommand(countQuery, conn))
                    {
                        int totalCategories = (int)countCmd.ExecuteScalar();
                        System.Diagnostics.Debug.WriteLine("Total active categories in database: " + totalCategories);

                        if (totalCategories == 0)
                        {
                            System.Diagnostics.Debug.WriteLine("WARNING: No active categories found! Running EnsureCategoriesExist again...");
                            EnsureCategoriesExist();
                        }
                    }

                    string query = "SELECT CategoryID, CategoryName FROM Categories WHERE IsActive = 1 ORDER BY COALESCE(DisplayOrder, 999), CategoryName";

                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        using (SqlDataReader reader = cmd.ExecuteReader())
                        {
                            ddlCategory.Items.Clear();
                            ddlCategory.Items.Add(new ListItem("Select Category", "0"));

                            int itemCount = 0;
                            while (reader.Read())
                            {
                                string categoryName = reader["CategoryName"].ToString();
                                string categoryID = reader["CategoryID"].ToString();

                                ddlCategory.Items.Add(new ListItem(categoryName, categoryID));
                                itemCount++;

                                System.Diagnostics.Debug.WriteLine("Added to portfolio dropdown: " + categoryName + " (ID: " + categoryID + ")");
                            }

                            System.Diagnostics.Debug.WriteLine("Portfolio dropdown loaded with " + itemCount + " categories (plus default)");
                            System.Diagnostics.Debug.WriteLine("Portfolio dropdown total items: " + ddlCategory.Items.Count);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine("Error loading category dropdown: " + ex.Message);
                // Add error option
                if (ddlCategory.Items.Count == 0)
                {
                    ddlCategory.Items.Add(new ListItem("Error loading categories - Please refresh", "0"));
                }
            }
        }

        private void LoadEditCategoryDropdown()
        {
            try
            {
                string connectionString = System.Configuration.ConfigurationManager.ConnectionStrings["LensLinkConnection"].ConnectionString;

                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    string query = "SELECT CategoryID, CategoryName FROM Categories WHERE IsActive = 1 ORDER BY COALESCE(DisplayOrder, 999), CategoryName";

                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        using (SqlDataReader reader = cmd.ExecuteReader())
                        {
                            DataTable dt = new DataTable();
                            dt.Load(reader);

                            rptEditCategories.DataSource = dt;
                            rptEditCategories.DataBind();

                            System.Diagnostics.Debug.WriteLine("Edit categories repeater loaded with " + dt.Rows.Count + " categories");

                            // Debug: Print each category
                            foreach (DataRow row in dt.Rows)
                            {
                                System.Diagnostics.Debug.WriteLine("Edit category: " + row["CategoryName"] + " (ID: " + row["CategoryID"] + ")");
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine("Error loading edit category dropdown: " + ex.Message);
            }
        }

        private void RefreshAllDropdowns()
        {
            try
            {
                System.Diagnostics.Debug.WriteLine("Refreshing all dropdowns...");
                LoadCategoryDropdown();
                LoadPricingCategoryDropdown();
                LoadEditCategoryDropdown();
                System.Diagnostics.Debug.WriteLine("All dropdowns refreshed.");
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine("Error refreshing dropdowns: " + ex.Message);
            }
        }

        protected void btnAddPricing_Click(object sender, EventArgs e)
        {
            try
            {
                System.Diagnostics.Debug.WriteLine("btnAddPricing_Click called");
                System.Diagnostics.Debug.WriteLine("Selected Category: " + ddlNewPricingCategory.SelectedValue);
                System.Diagnostics.Debug.WriteLine("Price Text: " + txtPrice.Text);

                if (ddlNewPricingCategory.SelectedValue == "0")
                {
                    ClientScript.RegisterStartupScript(this.GetType(), "alert", "alert('Please select a category');", true);
                    return;
                }

                decimal price;
                if (string.IsNullOrEmpty(txtPrice.Text) || !decimal.TryParse(txtPrice.Text, out price) || price < 0)
                {
                    ClientScript.RegisterStartupScript(this.GetType(), "alert", "alert('Please enter a valid price');", true);
                    return;
                }

                int userID = Login.GetCurrentUserID();
                int categoryID = Convert.ToInt32(ddlNewPricingCategory.SelectedValue);

                System.Diagnostics.Debug.WriteLine("Adding price - UserID: " + userID + ", CategoryID: " + categoryID + ", Price: " + price);

                AddOrUpdateCategoryPrice(userID, categoryID, price);

                ddlNewPricingCategory.SelectedIndex = 0;
                txtPrice.Text = "";

                LoadPricingData();

                ClientScript.RegisterStartupScript(this.GetType(), "alert", "alert('Price added successfully!');", true);
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine("Error in btnAddPricing_Click: " + ex.Message);
                ClientScript.RegisterStartupScript(this.GetType(), "alert", "alert('Error adding price: " + ex.Message + "');", true);
            }
        }

        protected void btnUploadPortfolio_Click(object sender, EventArgs e)
        {
            try
            {
                System.Diagnostics.Debug.WriteLine("btnUploadPortfolio_Click called");
                System.Diagnostics.Debug.WriteLine("HasFile: " + fuPortfolioImage.HasFile);
                System.Diagnostics.Debug.WriteLine("Selected Category: " + ddlCategory.SelectedValue);
                System.Diagnostics.Debug.WriteLine("Category dropdown items count: " + ddlCategory.Items.Count);
                System.Diagnostics.Debug.WriteLine("Title: " + txtTitle.Text);

                // Debug dropdown contents
                System.Diagnostics.Debug.WriteLine("Current dropdown options:");
                foreach (ListItem item in ddlCategory.Items)
                {
                    System.Diagnostics.Debug.WriteLine("  " + item.Text + " = " + item.Value);
                }

                if (!fuPortfolioImage.HasFile)
                {
                    ClientScript.RegisterStartupScript(this.GetType(), "alert", "alert('Please select an image file to upload');", true);
                    return;
                }

                string fileExtension = Path.GetExtension(fuPortfolioImage.FileName).ToLower();
                if (!(fileExtension == ".jpg" || fileExtension == ".jpeg" || fileExtension == ".png" || fileExtension == ".gif"))
                {
                    ClientScript.RegisterStartupScript(this.GetType(), "alert", "alert('Please select a valid image file (JPG, PNG, GIF)');", true);
                    return;
                }

                if (fuPortfolioImage.PostedFile.ContentLength > 10485760)
                {
                    ClientScript.RegisterStartupScript(this.GetType(), "alert", "alert('File size must be less than 10MB');", true);
                    return;
                }

                if (ddlCategory.SelectedValue == "0")
                {
                    // Try refreshing dropdowns in case they're empty
                    RefreshAllDropdowns();

                    if (ddlCategory.Items.Count <= 1) // Only has default option
                    {
                        ClientScript.RegisterStartupScript(this.GetType(), "alert", "alert('No categories available. Please contact administrator.');", true);
                    }
                    else
                    {
                        ClientScript.RegisterStartupScript(this.GetType(), "alert", "alert('Please select a category');", true);
                    }
                    return;
                }

                int userID = Login.GetCurrentUserID();
                string fileName = "portfolio_" + userID + "_" + DateTime.Now.Ticks + fileExtension;
                string folderPath = Server.MapPath("~/uploads/portfolio/");

                if (!Directory.Exists(folderPath))
                {
                    Directory.CreateDirectory(folderPath);
                }

                string filePath = folderPath + fileName;
                string relativePath = "~/uploads/portfolio/" + fileName;

                fuPortfolioImage.SaveAs(filePath);

                string title = string.IsNullOrEmpty(txtTitle.Text.Trim()) ? "Untitled" : txtTitle.Text.Trim();
                string description = txtDescription.Text.Trim();
                int categoryID = Convert.ToInt32(ddlCategory.SelectedValue);

                System.Diagnostics.Debug.WriteLine("Saving portfolio - UserID: " + userID + ", CategoryID: " + categoryID + ", Title: " + title);

                AddPortfolioImage(userID, relativePath, title, description, categoryID);

                txtTitle.Text = "";
                txtDescription.Text = "";
                ddlCategory.SelectedIndex = 0;

                LoadPortfolioImages();
                LoadCategories();

                ClientScript.RegisterStartupScript(this.GetType(), "alert", "alert('Image added to portfolio successfully!');", true);
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine("Error in btnUploadPortfolio_Click: " + ex.Message);
                ClientScript.RegisterStartupScript(this.GetType(), "alert", "alert('Error uploading file: " + ex.Message + "');", true);
            }
        }

        private void AddOrUpdateCategoryPrice(int userID, int categoryID, decimal price)
        {
            string connectionString = System.Configuration.ConfigurationManager.ConnectionStrings["LensLinkConnection"].ConnectionString;

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();

                // Get photographer ID
                string getPhotographerID = "SELECT PhotographerID FROM PhotographerProfiles WHERE UserID = @UserID";
                int photographerID;

                using (SqlCommand cmd = new SqlCommand(getPhotographerID, conn))
                {
                    cmd.Parameters.AddWithValue("@UserID", userID);
                    object result = cmd.ExecuteScalar();
                    if (result == null)
                    {
                        throw new Exception("Photographer profile not found");
                    }
                    photographerID = (int)result;
                }

                System.Diagnostics.Debug.WriteLine("Found PhotographerID: " + photographerID);

                // Check if pricing already exists
                string checkQuery = "SELECT COUNT(*) FROM ServicePricing WHERE PhotographerID = @PhotographerID AND CategoryID = @CategoryID";
                bool exists;

                using (SqlCommand cmd = new SqlCommand(checkQuery, conn))
                {
                    cmd.Parameters.AddWithValue("@PhotographerID", photographerID);
                    cmd.Parameters.AddWithValue("@CategoryID", categoryID);
                    exists = (int)cmd.ExecuteScalar() > 0;
                }

                System.Diagnostics.Debug.WriteLine("Pricing exists: " + exists);

                string query;
                if (exists)
                {
                    query = @"UPDATE ServicePricing 
                             SET Price = @Price, UpdatedAt = @UpdatedAt 
                             WHERE PhotographerID = @PhotographerID AND CategoryID = @CategoryID";
                }
                else
                {
                    query = @"INSERT INTO ServicePricing (PhotographerID, CategoryID, Price, CreatedAt, UpdatedAt) 
                             VALUES (@PhotographerID, @CategoryID, @Price, @CreatedAt, @UpdatedAt)";
                }

                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@PhotographerID", photographerID);
                    cmd.Parameters.AddWithValue("@CategoryID", categoryID);
                    cmd.Parameters.AddWithValue("@Price", price);
                    if (!exists)
                        cmd.Parameters.AddWithValue("@CreatedAt", DateTime.Now);
                    cmd.Parameters.AddWithValue("@UpdatedAt", DateTime.Now);

                    int rowsAffected = cmd.ExecuteNonQuery();
                    System.Diagnostics.Debug.WriteLine("Rows affected: " + rowsAffected);
                }
            }
        }

        private void AddPortfolioImage(int userID, string imagePath, string title, string description, int categoryID)
        {
            string connectionString = System.Configuration.ConfigurationManager.ConnectionStrings["LensLinkConnection"].ConnectionString;

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();

                // First get photographer ID
                string getPhotographerID = "SELECT PhotographerID FROM PhotographerProfiles WHERE UserID = @UserID";
                int photographerID;

                using (SqlCommand cmd = new SqlCommand(getPhotographerID, conn))
                {
                    cmd.Parameters.AddWithValue("@UserID", userID);
                    object result = cmd.ExecuteScalar();
                    if (result == null)
                    {
                        throw new Exception("Photographer profile not found");
                    }
                    photographerID = (int)result;
                }

                System.Diagnostics.Debug.WriteLine("Adding portfolio image - PhotographerID: " + photographerID);

                // Insert portfolio image
                string insertQuery = @"INSERT INTO PortfolioImages 
                                      (PhotographerID, ImagePath, Title, Description, CategoryID, UploadedAt, UpdatedAt, IsVisible) 
                                      VALUES 
                                      (@PhotographerID, @ImagePath, @Title, @Description, @CategoryID, @UploadedAt, @UpdatedAt, 1)";

                using (SqlCommand cmd = new SqlCommand(insertQuery, conn))
                {
                    cmd.Parameters.AddWithValue("@PhotographerID", photographerID);
                    cmd.Parameters.AddWithValue("@ImagePath", imagePath);
                    cmd.Parameters.AddWithValue("@Title", title);
                    cmd.Parameters.AddWithValue("@Description", description ?? "");
                    cmd.Parameters.AddWithValue("@CategoryID", categoryID);
                    cmd.Parameters.AddWithValue("@UploadedAt", DateTime.Now);
                    cmd.Parameters.AddWithValue("@UpdatedAt", DateTime.Now);

                    int rowsAffected = cmd.ExecuteNonQuery();
                    System.Diagnostics.Debug.WriteLine("Portfolio image inserted, rows affected: " + rowsAffected);
                }
            }
        }

        private void UploadProfilePicture()
        {
            if (fuProfilePicture.HasFile)
            {
                try
                {
                    string fileExtension = Path.GetExtension(fuProfilePicture.FileName).ToLower();
                    if (fileExtension == ".jpg" || fileExtension == ".jpeg" || fileExtension == ".png" || fileExtension == ".gif")
                    {
                        if (fuProfilePicture.PostedFile.ContentLength <= 5242880)
                        {
                            int userID = Login.GetCurrentUserID();
                            string fileName = "profile_" + userID + "_" + DateTime.Now.Ticks + fileExtension;
                            string folderPath = Server.MapPath("~/uploads/profiles/");

                            if (!Directory.Exists(folderPath))
                            {
                                Directory.CreateDirectory(folderPath);
                            }

                            string filePath = folderPath + fileName;
                            string relativePath = "~/uploads/profiles/" + fileName;

                            // Delete old profile picture if exists
                            string oldImagePath = imgProfile.ImageUrl;
                            if (!string.IsNullOrEmpty(oldImagePath) && oldImagePath != "~/assets/images/default-profile.png")
                            {
                                string oldFilePath = Server.MapPath(oldImagePath);
                                if (File.Exists(oldFilePath))
                                {
                                    File.Delete(oldFilePath);
                                }
                            }

                            fuProfilePicture.SaveAs(filePath);
                            UpdateProfilePicture(userID, relativePath);
                            imgProfile.ImageUrl = relativePath;

                            ClientScript.RegisterStartupScript(this.GetType(), "alert", "alert('Profile picture updated successfully!');", true);
                        }
                        else
                        {
                            ClientScript.RegisterStartupScript(this.GetType(), "alert", "alert('File size must be less than 5MB');", true);
                        }
                    }
                    else
                    {
                        ClientScript.RegisterStartupScript(this.GetType(), "alert", "alert('Please select a valid image file (JPG, PNG, GIF)');", true);
                    }
                }
                catch (Exception ex)
                {
                    ClientScript.RegisterStartupScript(this.GetType(), "alert", "alert('Error uploading file: " + ex.Message + "');", true);
                }
            }

            hdnOperation.Value = "";
        }

        private void EditPortfolioImage()
        {
            try
            {
                int imageID = Convert.ToInt32(hdnImageID.Value);
                string title = hdnEditTitle.Value;
                string description = hdnEditDescription.Value;
                int categoryID = Convert.ToInt32(hdnEditCategoryID.Value);

                if (string.IsNullOrEmpty(title))
                    title = "Untitled";

                if (categoryID == 0)
                {
                    ClientScript.RegisterStartupScript(this.GetType(), "alert", "alert('Please select a valid category');", true);
                    return;
                }

                string connectionString = System.Configuration.ConfigurationManager.ConnectionStrings["LensLinkConnection"].ConnectionString;

                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();

                    // First verify that this image belongs to the current user
                    string verifyQuery = @"SELECT COUNT(*) FROM PortfolioImages pi 
                                         INNER JOIN PhotographerProfiles pp ON pi.PhotographerID = pp.PhotographerID 
                                         WHERE pi.ImageID = @ImageID AND pp.UserID = @UserID";

                    using (SqlCommand verifyCmd = new SqlCommand(verifyQuery, conn))
                    {
                        verifyCmd.Parameters.AddWithValue("@ImageID", imageID);
                        verifyCmd.Parameters.AddWithValue("@UserID", Login.GetCurrentUserID());

                        int count = (int)verifyCmd.ExecuteScalar();
                        if (count == 0)
                        {
                            ClientScript.RegisterStartupScript(this.GetType(), "alert", "alert('Image not found or access denied');", true);
                            return;
                        }
                    }

                    // Update the image
                    string updateQuery = @"UPDATE PortfolioImages 
                                         SET Title = @Title, Description = @Description, CategoryID = @CategoryID, UpdatedAt = @UpdatedAt
                                         WHERE ImageID = @ImageID";

                    using (SqlCommand cmd = new SqlCommand(updateQuery, conn))
                    {
                        cmd.Parameters.AddWithValue("@Title", title);
                        cmd.Parameters.AddWithValue("@Description", description ?? "");
                        cmd.Parameters.AddWithValue("@CategoryID", categoryID);
                        cmd.Parameters.AddWithValue("@UpdatedAt", DateTime.Now);
                        cmd.Parameters.AddWithValue("@ImageID", imageID);

                        int rowsAffected = cmd.ExecuteNonQuery();

                        if (rowsAffected > 0)
                        {
                            LoadPortfolioImages();
                            LoadCategories();
                            ClientScript.RegisterStartupScript(this.GetType(), "alert", "alert('Image updated successfully!');", true);
                        }
                        else
                        {
                            ClientScript.RegisterStartupScript(this.GetType(), "alert", "alert('Failed to update image');", true);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                ClientScript.RegisterStartupScript(this.GetType(), "alert", "alert('Error updating image: " + ex.Message + "');", true);
            }

            // Clear the operation
            hdnOperation.Value = "";
            hdnImageID.Value = "";
            hdnEditTitle.Value = "";
            hdnEditDescription.Value = "";
            hdnEditCategoryID.Value = "";
        }

        private void DeletePortfolioImage()
        {
            try
            {
                int imageID = Convert.ToInt32(hdnImageID.Value);
                int userID = Login.GetCurrentUserID();
                string connectionString = System.Configuration.ConfigurationManager.ConnectionStrings["LensLinkConnection"].ConnectionString;

                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();

                    // First verify that this image belongs to the current user and get image path
                    string getImageQuery = @"SELECT pi.ImagePath FROM PortfolioImages pi 
                                           INNER JOIN PhotographerProfiles pp ON pi.PhotographerID = pp.PhotographerID 
                                           WHERE pi.ImageID = @ImageID AND pp.UserID = @UserID";
                    string imagePath = "";

                    using (SqlCommand cmd = new SqlCommand(getImageQuery, conn))
                    {
                        cmd.Parameters.AddWithValue("@ImageID", imageID);
                        cmd.Parameters.AddWithValue("@UserID", userID);

                        object result = cmd.ExecuteScalar();
                        if (result == null)
                        {
                            ClientScript.RegisterStartupScript(this.GetType(), "alert", "alert('Image not found or access denied');", true);
                            return;
                        }
                        imagePath = result.ToString();
                    }

                    // Delete from database
                    string deleteQuery = "DELETE FROM PortfolioImages WHERE ImageID = @ImageID";
                    using (SqlCommand cmd = new SqlCommand(deleteQuery, conn))
                    {
                        cmd.Parameters.AddWithValue("@ImageID", imageID);
                        int rowsAffected = cmd.ExecuteNonQuery();

                        if (rowsAffected > 0)
                        {
                            // Delete file from server
                            if (!string.IsNullOrEmpty(imagePath))
                            {
                                string filePath = Server.MapPath(imagePath);
                                if (File.Exists(filePath))
                                {
                                    try
                                    {
                                        File.Delete(filePath);
                                    }
                                    catch (Exception fileEx)
                                    {
                                        System.Diagnostics.Debug.WriteLine("Error deleting file: " + fileEx.Message);
                                    }
                                }
                            }

                            LoadPortfolioImages();
                            LoadCategories();
                            ClientScript.RegisterStartupScript(this.GetType(), "alert", "alert('Image deleted successfully!');", true);
                        }
                        else
                        {
                            ClientScript.RegisterStartupScript(this.GetType(), "alert", "alert('Failed to delete image');", true);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                ClientScript.RegisterStartupScript(this.GetType(), "alert", "alert('Error deleting image: " + ex.Message + "');", true);
            }

            hdnOperation.Value = "";
            hdnImageID.Value = "";
        }

        private void EditCategoryPrice()
        {
            try
            {
                int categoryID = Convert.ToInt32(hdnCategoryID.Value);
                decimal price = Convert.ToDecimal(txtPrice.Text);
                int userID = Login.GetCurrentUserID();

                AddOrUpdateCategoryPrice(userID, categoryID, price);

                hdnOperation.Value = "";
                hdnCategoryID.Value = "";
                txtPrice.Text = "";

                LoadPricingData();

                ClientScript.RegisterStartupScript(this.GetType(), "alert", "alert('Price updated successfully!');", true);
            }
            catch (Exception ex)
            {
                ClientScript.RegisterStartupScript(this.GetType(), "alert", "alert('Error updating price: " + ex.Message + "');", true);
            }
        }

        private void UpdateProfilePicture(int userID, string imagePath)
        {
            string connectionString = System.Configuration.ConfigurationManager.ConnectionStrings["LensLinkConnection"].ConnectionString;

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();
                string query = "UPDATE Users SET ProfilePicture = @ProfilePicture WHERE UserID = @UserID";

                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@ProfilePicture", imagePath);
                    cmd.Parameters.AddWithValue("@UserID", userID);
                    cmd.ExecuteNonQuery();
                }
            }
        }

        protected void rptPortfolioImages_ItemDataBound(object sender, RepeaterItemEventArgs e)
        {
            if (e.Item.ItemType == ListItemType.Item || e.Item.ItemType == ListItemType.AlternatingItem)
            {
                DataRowView drv = (DataRowView)e.Item.DataItem;

                // Handle empty titles and descriptions
                if (string.IsNullOrEmpty(drv["Title"].ToString()))
                {
                    drv["Title"] = "Untitled";
                }

                if (string.IsNullOrEmpty(drv["Description"].ToString()))
                {
                    drv["Description"] = "";
                }

                // Use thumbnail if available, otherwise use main image
                string imagePath = !string.IsNullOrEmpty(drv["ThumbnailPath"].ToString())
                    ? drv["ThumbnailPath"].ToString()
                    : drv["ImagePath"].ToString();

                drv["ImagePath"] = imagePath;
            }
        }
    }
}