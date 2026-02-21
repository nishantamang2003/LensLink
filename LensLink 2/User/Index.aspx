<%@ Page Title="Welcome to LensLink" Language="C#" MasterPageFile="~/site.Master" AutoEventWireup="true" CodeBehind="Index.aspx.cs" Inherits="LensLink_2.User.Index" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
<style>
    /* Global Reset */
    * {
        margin: 0;
        padding: 0;
        box-sizing: border-box;
        font-family: "Poppins", sans-serif;
    }

    body {
        background-color: #121212;
        color: #ddd;
        line-height: 1.6;
    }

    /* Hero Section */
    .hero {
        background: linear-gradient(rgba(0, 0, 0, 0.65), rgba(0, 0, 0, 0.85)),
            url('https://images.unsplash.com/photo-1500530855697-b586d89ba3ee?ixlib=rb-4.0.3&auto=format&fit=crop&w=1920&q=80')
            center/cover no-repeat;
        color: #fff;
        text-align: center;
        padding: 150px 30px;
        border-bottom-left-radius: 40px;
        border-bottom-right-radius: 40px;
        box-shadow: 0 8px 25px rgba(0,0,0,0.25);
    }

    .hero h1 {
        font-size: 3.5rem;
        font-weight: 700;
        margin-bottom: 1rem;
        letter-spacing: 2px;
    }

    .hero p {
        font-size: 1.2rem;
        max-width: 650px;
        margin: 0 auto;
        opacity: 0.9;
    }

    /* Get Started Button */
    .btn-get-started {
        margin-top: 2rem;
        padding: 12px 28px;
        background: #ff4c29;
        color: #fff;
        border: none;
        border-radius: 30px;
        font-size: 1.1rem;
        font-weight: 600;
        cursor: pointer;
        transition: all 0.3s ease;
        text-transform: uppercase;
        box-shadow: 0 6px 18px rgba(0,0,0,0.25);
    }

    .btn-get-started:hover {
        background: #e84321;
        transform: translateY(-3px);
        box-shadow: 0 8px 22px rgba(0,0,0,0.35);
    }

    /* Section Styling */
    .section {
        padding: 80px 30px;
        text-align: center;
        background-color: #181818;
        color: #ccc;
    }

    .section h2 {
        font-size: 2.4rem;
        margin-bottom: 1rem;
        color: #fff;
        position: relative;
        display: inline-block;
    }

    .section h2::after {
        content: "";
        display: block;
        width: 60px;
        height: 3px;
        background: #ff4c29; /* accent orange */
        margin: 10px auto 0;
        border-radius: 3px;
    }

    .section p {
        font-size: 1rem;
        max-width: 800px;
        margin: 0 auto;
        color: #bbb;
    }

    /* Card Container */
    .card-container {
        display: flex;
        flex-wrap: wrap;
        justify-content: center;
        gap: 30px;
        margin-top: 3rem;
    }

    /* Card */
    .card {
        background: #1f1f1f;
        padding: 25px;
        border-radius: 16px;
        box-shadow: 0 6px 18px rgba(0,0,0,0.3);
        width: 280px;
        text-align: left;
        transition: all 0.3s ease;
        border: 1px solid #2c2c2c;
    }

    .card:hover {
        transform: translateY(-8px);
        box-shadow: 0 10px 25px rgba(0,0,0,0.5);
        border-color: #ff4c29;
    }

    .card h3 {
        font-size: 1.3rem;
        margin-bottom: 0.6rem;
        color: #fff;
    }

    .card p {
        font-size: 0.95rem;
        color: #aaa;
    }

    /* Responsive */
    @media (max-width: 992px) {
        .hero h1 {
            font-size: 2.5rem;
        }
        .hero p {
            font-size: 1rem;
        }
        .card {
            width: 90%;
        }
    }

    @media (max-width: 600px) {
        .hero {
            padding: 100px 20px;
        }
        .hero h1 {
            font-size: 2rem;
        }
    }
</style>
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    
    <!-- Hero Section -->
    <section class="hero">
        <h1>Capture Moments. Hire Photographers.</h1>
        <p>Welcome to LensLink, your trusted platform to book verified photographers for any occasion, from portraits to professional events.</p>
        <asp:Button ID="btnGetStarted" runat="server" Text="Get Started" CssClass="btn-get-started" OnClick="btnGetStarted_Click" />
    </section>

    <!-- Our Services -->
    <section class="section">
        <h2>Our Services</h2>
        <p>We offer professional photography services tailored to your needs whether it's weddings, fashion, products, or corporate events.</p>
        <div class="card-container">
            <div class="card">
                <h3>Wedding Photography</h3>
                <p>Capture your special day with our experienced wedding photographers who know how to freeze love in time.</p>
            </div>
            <div class="card">
                <h3>Product Shoots</h3>
                <p>Professional product images that sell — perfect for your e-commerce or marketing needs.</p>
            </div>
            <div class="card">
                <h3>Event Coverage</h3>
                <p>From corporate events to private parties, we cover it all with professional-grade precision.</p>
            </div>
            <div class="card">
                <h3>Fashion & Portraits</h3>
                <p>Book fashion photographers or get personal portraits with lighting and angles that stand out.</p>
            </div>
        </div>
    </section>

    <!-- How It Works -->
    <section class="section">
        <h2>How It Works</h2>
        <p>Finding and booking a professional photographer is as easy as 1-2-3.</p>
        <div class="card-container">
            <div class="card">
                <h3>1. Search</h3>
                <p>Browse our platform by location or service type to find the right photographer for your project.</p>
            </div>
            <div class="card">
                <h3>2. Book</h3>
                <p>Compare portfolios, check availability, and book directly with secure payments.</p>
            </div>
            <div class="card">
                <h3>3. Shoot</h3>
                <p>Meet your photographer and let the camera do the magic. Get high-quality results every time.</p>
            </div>
        </div>
    </section>

    <!-- Why Choose Us -->
    <section class="section">
        <h2>Why Choose LensLink?</h2>
        <p>We're committed to connecting you with top-rated photographers, backed by a platform that makes booking simple and stress-free.</p>
        <div class="card-container">
            <div class="card">
                <h3>Verified Professionals</h3>
                <p>Every photographer is screened for quality and professionalism before being listed.</p>
            </div>
            <div class="card">
                <h3>Customer Support</h3>
                <p>Need help? Our support team is always available to assist with your booking or questions.</p>
            </div>
        </div>
    </section>
</asp:Content>
