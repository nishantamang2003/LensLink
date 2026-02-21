using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Web.UI;
using System.Collections.Generic;
using System.Globalization;
using Newtonsoft.Json;

namespace LensLink_2.Photographer
{
    public partial class Analytics : System.Web.UI.Page
    {
        private int photographerId;
        private string connectionString = ConfigurationManager.ConnectionStrings["LensLinkConnection"].ConnectionString;

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                if (Session["UserID"] == null)
                {
                    Response.Redirect("~/User/Index.aspx");
                    return;
                }

                photographerId = GetPhotographerId(Convert.ToInt32(Session["UserID"]));
                if (photographerId == 0)
                {
                    Response.Redirect("~/User/Index.aspx");
                    return;
                }

                SetDefaultDates();
                LoadAnalyticsData();
            }
        }

        private int GetPhotographerId(int userId)
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                string query = "SELECT PhotographerID FROM PhotographerProfiles WHERE UserID = @UserID";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@UserID", userId);

                conn.Open();
                object result = cmd.ExecuteScalar();
                return result != null ? Convert.ToInt32(result) : 0;
            }
        }

        private void SetDefaultDates()
        {
            DateTime endDate = DateTime.Now;
            DateTime startDate = endDate.AddDays(-365); // Default to last year

            txtStartDate.Text = startDate.ToString("yyyy-MM-dd");
            txtEndDate.Text = endDate.ToString("yyyy-MM-dd");
        }

        protected void btnApplyFilters_Click(object sender, EventArgs e)
        {
            photographerId = GetPhotographerId(Convert.ToInt32(Session["UserID"]));

            // Handle predefined time ranges
            if (!string.IsNullOrEmpty(ddlTimeRange.SelectedValue) && ddlTimeRange.SelectedValue != "0")
            {
                int days = Convert.ToInt32(ddlTimeRange.SelectedValue);
                DateTime endDate = DateTime.Now;
                DateTime startDate = endDate.AddDays(-days);

                txtStartDate.Text = startDate.ToString("yyyy-MM-dd");
                txtEndDate.Text = endDate.ToString("yyyy-MM-dd");
            }

            LoadAnalyticsData();
        }

        private void LoadAnalyticsData()
        {
            DateTime startDate, endDate;
            if (!DateTime.TryParse(txtStartDate.Text, out startDate))
                startDate = DateTime.Now.AddDays(-365);
            if (!DateTime.TryParse(txtEndDate.Text, out endDate))
                endDate = DateTime.Now;

            LoadOverviewStats(startDate, endDate);
            LoadRevenueData(startDate, endDate);
            LoadBookingStatusData(startDate, endDate);
            LoadEventTypeData(startDate, endDate);
            LoadMonthlyBookingsData(startDate, endDate);
            LoadPaymentStatusData(startDate, endDate);
            LoadAverageValueData(startDate, endDate);
        }

        private void LoadOverviewStats(DateTime startDate, DateTime endDate)
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();

                // Total Revenue
                string revenueQuery = @"
                    SELECT ISNULL(SUM(p.PhotographerEarnings), 0) as TotalRevenue
                    FROM Bookings b
                    INNER JOIN Payments p ON b.BookingID = p.BookingID
                    WHERE b.PhotographerID = @PhotographerID 
                    AND b.BookingDate BETWEEN @StartDate AND @EndDate
                    AND p.Status = 'Completed'";

                SqlCommand cmd = new SqlCommand(revenueQuery, conn);
                cmd.Parameters.AddWithValue("@PhotographerID", photographerId);
                cmd.Parameters.AddWithValue("@StartDate", startDate);
                cmd.Parameters.AddWithValue("@EndDate", endDate);

                decimal totalRevenue = Convert.ToDecimal(cmd.ExecuteScalar());
                litTotalRevenue.Text = totalRevenue.ToString("C");

                // Total Bookings
                string bookingsQuery = @"
                    SELECT COUNT(*) 
                    FROM Bookings 
                    WHERE PhotographerID = @PhotographerID 
                    AND BookingDate BETWEEN @StartDate AND @EndDate";

                cmd.CommandText = bookingsQuery;
                int totalBookings = Convert.ToInt32(cmd.ExecuteScalar());
                litTotalBookings.Text = totalBookings.ToString();

                // Unique Clients
                string clientsQuery = @"
                    SELECT COUNT(DISTINCT ClientID) 
                    FROM Bookings 
                    WHERE PhotographerID = @PhotographerID 
                    AND BookingDate BETWEEN @StartDate AND @EndDate";

                cmd.CommandText = clientsQuery;
                int uniqueClients = Convert.ToInt32(cmd.ExecuteScalar());
                litUniqueClients.Text = uniqueClients.ToString();

                // Average Rating
                string ratingQuery = @"
                    SELECT ISNULL(AVG(CAST(Rating AS DECIMAL(3,2))), 0) 
                    FROM Reviews 
                    WHERE PhotographerID = @PhotographerID AND IsVisible = 1";

                cmd.CommandText = ratingQuery;
                cmd.Parameters.Clear();
                cmd.Parameters.AddWithValue("@PhotographerID", photographerId);

                decimal avgRating = Convert.ToDecimal(cmd.ExecuteScalar());
                litAverageRating.Text = avgRating.ToString("F1");
            }
        }

        private void LoadRevenueData(DateTime startDate, DateTime endDate)
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                string query = @"
                    SELECT 
                        CONVERT(DATE, b.BookingDate) as BookingDate,
                        ISNULL(SUM(p.PhotographerEarnings), 0) as DailyRevenue
                    FROM Bookings b
                    LEFT JOIN Payments p ON b.BookingID = p.BookingID AND p.Status = 'Completed'
                    WHERE b.PhotographerID = @PhotographerID 
                    AND b.BookingDate BETWEEN @StartDate AND @EndDate
                    GROUP BY CONVERT(DATE, b.BookingDate)
                    ORDER BY CONVERT(DATE, b.BookingDate)";

                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@PhotographerID", photographerId);
                cmd.Parameters.AddWithValue("@StartDate", startDate);
                cmd.Parameters.AddWithValue("@EndDate", endDate);

                conn.Open();
                DataTable dt = new DataTable();
                dt.Load(cmd.ExecuteReader());

                var revenueData = new List<object>();
                foreach (DataRow row in dt.Rows)
                {
                    revenueData.Add(new
                    {
                        date = Convert.ToDateTime(row["BookingDate"]).ToString("MMM dd"),
                        revenue = Convert.ToDecimal(row["DailyRevenue"])
                    });
                }

                hdnRevenueData.Value = JsonConvert.SerializeObject(revenueData);
            }
        }

        private void LoadBookingStatusData(DateTime startDate, DateTime endDate)
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                string query = @"
                    SELECT 
                        Status,
                        COUNT(*) as Count
                    FROM Bookings 
                    WHERE PhotographerID = @PhotographerID 
                    AND BookingDate BETWEEN @StartDate AND @EndDate
                    GROUP BY Status";

                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@PhotographerID", photographerId);
                cmd.Parameters.AddWithValue("@StartDate", startDate);
                cmd.Parameters.AddWithValue("@EndDate", endDate);

                conn.Open();
                DataTable dt = new DataTable();
                dt.Load(cmd.ExecuteReader());

                var statusData = new List<object>();
                foreach (DataRow row in dt.Rows)
                {
                    statusData.Add(new
                    {
                        status = row["Status"].ToString(),
                        count = Convert.ToInt32(row["Count"])
                    });
                }

                hdnStatusData.Value = JsonConvert.SerializeObject(statusData);
            }
        }

        private void LoadEventTypeData(DateTime startDate, DateTime endDate)
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                string query = @"
                    SELECT 
                        EventType,
                        COUNT(*) as Count
                    FROM Bookings 
                    WHERE PhotographerID = @PhotographerID 
                    AND BookingDate BETWEEN @StartDate AND @EndDate
                    AND EventType IS NOT NULL
                    GROUP BY EventType
                    ORDER BY COUNT(*) DESC";

                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@PhotographerID", photographerId);
                cmd.Parameters.AddWithValue("@StartDate", startDate);
                cmd.Parameters.AddWithValue("@EndDate", endDate);

                conn.Open();
                DataTable dt = new DataTable();
                dt.Load(cmd.ExecuteReader());

                var eventTypeData = new List<object>();
                foreach (DataRow row in dt.Rows)
                {
                    eventTypeData.Add(new
                    {
                        eventType = row["EventType"].ToString(),
                        count = Convert.ToInt32(row["Count"])
                    });
                }

                hdnEventTypeData.Value = JsonConvert.SerializeObject(eventTypeData);
            }
        }

        private void LoadMonthlyBookingsData(DateTime startDate, DateTime endDate)
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                string query = @"
                    SELECT 
                        FORMAT(BookingDate, 'yyyy-MM') as YearMonth,
                        FORMAT(BookingDate, 'MMM yyyy') as MonthName,
                        COUNT(*) as BookingCount
                    FROM Bookings 
                    WHERE PhotographerID = @PhotographerID 
                    AND BookingDate BETWEEN @StartDate AND @EndDate
                    GROUP BY FORMAT(BookingDate, 'yyyy-MM'), FORMAT(BookingDate, 'MMM yyyy')
                    ORDER BY FORMAT(BookingDate, 'yyyy-MM')";

                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@PhotographerID", photographerId);
                cmd.Parameters.AddWithValue("@StartDate", startDate);
                cmd.Parameters.AddWithValue("@EndDate", endDate);

                conn.Open();
                DataTable dt = new DataTable();
                dt.Load(cmd.ExecuteReader());

                var monthlyData = new List<object>();
                foreach (DataRow row in dt.Rows)
                {
                    monthlyData.Add(new
                    {
                        month = row["MonthName"].ToString(),
                        bookings = Convert.ToInt32(row["BookingCount"])
                    });
                }

                hdnMonthlyData.Value = JsonConvert.SerializeObject(monthlyData);
            }
        }

        private void LoadPaymentStatusData(DateTime startDate, DateTime endDate)
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                string query = @"
                    SELECT 
                        p.Status,
                        COUNT(*) as Count
                    FROM Bookings b
                    INNER JOIN Payments p ON b.BookingID = p.BookingID
                    WHERE b.PhotographerID = @PhotographerID 
                    AND b.BookingDate BETWEEN @StartDate AND @EndDate
                    GROUP BY p.Status";

                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@PhotographerID", photographerId);
                cmd.Parameters.AddWithValue("@StartDate", startDate);
                cmd.Parameters.AddWithValue("@EndDate", endDate);

                conn.Open();
                DataTable dt = new DataTable();
                dt.Load(cmd.ExecuteReader());

                var paymentStatusData = new List<object>();
                foreach (DataRow row in dt.Rows)
                {
                    paymentStatusData.Add(new
                    {
                        status = row["Status"].ToString(),
                        count = Convert.ToInt32(row["Count"])
                    });
                }

                hdnPaymentStatusData.Value = JsonConvert.SerializeObject(paymentStatusData);
            }
        }

        private void LoadAverageValueData(DateTime startDate, DateTime endDate)
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                string query = @"
                    SELECT 
                        EventType,
                        AVG(CAST(ISNULL(FinalPrice, 0) AS DECIMAL(10,2))) as AvgValue,
                        COUNT(*) as BookingCount
                    FROM Bookings 
                    WHERE PhotographerID = @PhotographerID 
                    AND BookingDate BETWEEN @StartDate AND @EndDate
                    AND EventType IS NOT NULL
                    AND FinalPrice IS NOT NULL
                    GROUP BY EventType
                    HAVING COUNT(*) > 0
                    ORDER BY AVG(CAST(ISNULL(FinalPrice, 0) AS DECIMAL(10,2))) DESC";

                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@PhotographerID", photographerId);
                cmd.Parameters.AddWithValue("@StartDate", startDate);
                cmd.Parameters.AddWithValue("@EndDate", endDate);

                conn.Open();
                DataTable dt = new DataTable();
                dt.Load(cmd.ExecuteReader());

                var avgValueData = new List<object>();
                foreach (DataRow row in dt.Rows)
                {
                    avgValueData.Add(new
                    {
                        eventType = row["EventType"].ToString(),
                        avgValue = Convert.ToDecimal(row["AvgValue"]),
                        bookingCount = Convert.ToInt32(row["BookingCount"])
                    });
                }

                hdnAvgValueData.Value = JsonConvert.SerializeObject(avgValueData);
            }
        }

        // Additional helper methods for enhanced analytics

        private void LoadSeasonalTrends(DateTime startDate, DateTime endDate)
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                string query = @"
                    SELECT 
                        CASE 
                            WHEN MONTH(EventDate) IN (12, 1, 2) THEN 'Winter'
                            WHEN MONTH(EventDate) IN (3, 4, 5) THEN 'Spring'
                            WHEN MONTH(EventDate) IN (6, 7, 8) THEN 'Summer'
                            WHEN MONTH(EventDate) IN (9, 10, 11) THEN 'Fall'
                        END as Season,
                        COUNT(*) as BookingCount,
                        AVG(CAST(ISNULL(FinalPrice, 0) AS DECIMAL(10,2))) as AvgPrice
                    FROM Bookings 
                    WHERE PhotographerID = @PhotographerID 
                    AND BookingDate BETWEEN @StartDate AND @EndDate
                    AND EventDate IS NOT NULL
                    GROUP BY 
                        CASE 
                            WHEN MONTH(EventDate) IN (12, 1, 2) THEN 'Winter'
                            WHEN MONTH(EventDate) IN (3, 4, 5) THEN 'Spring'
                            WHEN MONTH(EventDate) IN (6, 7, 8) THEN 'Summer'
                            WHEN MONTH(EventDate) IN (9, 10, 11) THEN 'Fall'
                        END
                    ORDER BY BookingCount DESC";

                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@PhotographerID", photographerId);
                cmd.Parameters.AddWithValue("@StartDate", startDate);
                cmd.Parameters.AddWithValue("@EndDate", endDate);

                conn.Open();
                DataTable dt = new DataTable();
                dt.Load(cmd.ExecuteReader());

                var seasonalData = new List<object>();
                foreach (DataRow row in dt.Rows)
                {
                    if (row["Season"] != DBNull.Value)
                    {
                        seasonalData.Add(new
                        {
                            season = row["Season"].ToString(),
                            bookings = Convert.ToInt32(row["BookingCount"]),
                            avgPrice = Convert.ToDecimal(row["AvgPrice"])
                        });
                    }
                }

                // You can add another hidden field and chart for seasonal data if needed
                // hdnSeasonalData.Value = JsonConvert.SerializeObject(seasonalData);
            }
        }

        private void LoadClientRetentionData(DateTime startDate, DateTime endDate)
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                string query = @"
                    SELECT 
                        ClientID,
                        COUNT(*) as BookingCount,
                        MIN(BookingDate) as FirstBooking,
                        MAX(BookingDate) as LastBooking,
                        SUM(ISNULL(FinalPrice, 0)) as TotalSpent
                    FROM Bookings 
                    WHERE PhotographerID = @PhotographerID 
                    AND BookingDate BETWEEN @StartDate AND @EndDate
                    GROUP BY ClientID
                    HAVING COUNT(*) > 1  -- Repeat customers only
                    ORDER BY BookingCount DESC, TotalSpent DESC";

                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@PhotographerID", photographerId);
                cmd.Parameters.AddWithValue("@StartDate", startDate);
                cmd.Parameters.AddWithValue("@EndDate", endDate);

                conn.Open();
                DataTable dt = new DataTable();
                dt.Load(cmd.ExecuteReader());

                var retentionData = new List<object>();
                foreach (DataRow row in dt.Rows)
                {
                    retentionData.Add(new
                    {
                        clientId = Convert.ToInt32(row["ClientID"]),
                        bookingCount = Convert.ToInt32(row["BookingCount"]),
                        totalSpent = Convert.ToDecimal(row["TotalSpent"]),
                        daysBetween = ((DateTime)row["LastBooking"] - (DateTime)row["FirstBooking"]).Days
                    });
                }

                // Can be used for client retention analysis
            }
        }

        private void LoadBookingLeadTime(DateTime startDate, DateTime endDate)
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                string query = @"
                    SELECT 
                        EventType,
                        AVG(CAST(DATEDIFF(day, BookingDate, EventDate) AS FLOAT)) as AvgLeadTimeDays,
                        MIN(DATEDIFF(day, BookingDate, EventDate)) as MinLeadTime,
                        MAX(DATEDIFF(day, BookingDate, EventDate)) as MaxLeadTime
                    FROM Bookings 
                    WHERE PhotographerID = @PhotographerID 
                    AND BookingDate BETWEEN @StartDate AND @EndDate
                    AND EventDate IS NOT NULL
                    AND EventDate > BookingDate  -- Only future bookings
                    GROUP BY EventType
                    ORDER BY AvgLeadTimeDays DESC";

                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@PhotographerID", photographerId);
                cmd.Parameters.AddWithValue("@StartDate", startDate);
                cmd.Parameters.AddWithValue("@EndDate", endDate);

                conn.Open();
                DataTable dt = new DataTable();
                dt.Load(cmd.ExecuteReader());

                var leadTimeData = new List<object>();
                foreach (DataRow row in dt.Rows)
                {
                    leadTimeData.Add(new
                    {
                        eventType = row["EventType"].ToString(),
                        avgLeadTime = Math.Round(Convert.ToDouble(row["AvgLeadTimeDays"]), 1),
                        minLeadTime = Convert.ToInt32(row["MinLeadTime"]),
                        maxLeadTime = Convert.ToInt32(row["MaxLeadTime"])
                    });
                }

                // Can be used for booking lead time analysis
            }
        }

        private void LoadPeakHoursData(DateTime startDate, DateTime endDate)
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                string query = @"
                    SELECT 
                        DATEPART(HOUR, StartTime) as Hour,
                        COUNT(*) as BookingCount
                    FROM Bookings 
                    WHERE PhotographerID = @PhotographerID 
                    AND BookingDate BETWEEN @StartDate AND @EndDate
                    AND StartTime IS NOT NULL
                    GROUP BY DATEPART(HOUR, StartTime)
                    ORDER BY DATEPART(HOUR, StartTime)";

                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@PhotographerID", photographerId);
                cmd.Parameters.AddWithValue("@StartDate", startDate);
                cmd.Parameters.AddWithValue("@EndDate", endDate);

                conn.Open();
                DataTable dt = new DataTable();
                dt.Load(cmd.ExecuteReader());

                var peakHoursData = new List<object>();
                foreach (DataRow row in dt.Rows)
                {
                    int hour = Convert.ToInt32(row["Hour"]);
                    string timeLabel = hour == 0 ? "12 AM" :
                                     hour < 12 ? hour + " AM" :
                                     hour == 12 ? "12 PM" :
                                     (hour - 12) + " PM";

                    peakHoursData.Add(new
                    {
                        hour = timeLabel,
                        bookings = Convert.ToInt32(row["BookingCount"])
                    });
                }

                // Can be used for peak hours analysis
            }
        }
    }
}