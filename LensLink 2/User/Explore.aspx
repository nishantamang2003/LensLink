<%@ Page Title="Explore Photography" Language="C#" MasterPageFile="~/site.master" AutoEventWireup="true" CodeBehind="Default.aspx.cs" Inherits="LensLink_2.Default" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <!-- Bootstrap CSS -->
    <link href="https://cdn.jsdelivr.net/npm/bootstrap@5.3.0/dist/css/bootstrap.min.css" rel="stylesheet">
    <!-- Font Awesome -->
    <link rel="stylesheet" href="https://cdnjs.cloudflare.com/ajax/libs/font-awesome/6.4.0/css/all.min.css">
    <!-- Google Fonts -->
    <link href="https://fonts.googleapis.com/css2?family=Poppins:wght@300;400;500;600;700&display=swap" rel="stylesheet">

    <style>
        body {
            font-family: 'Poppins', sans-serif;
            color: #ddd;
            background-color: #121212;
        }
         a {
     text-decoration: none;
     transition: all 0.3s ease;
 }

        h1, h2, h3, h4 {
            color: #fff;
        }

        p, .lead, .text-muted {
            color: #bbb !important;
        }

        /* Carousel Styles */
        .hero-carousel {
            height: 80vh;
            position: relative;
        }

        .carousel-item {
            height: 80vh;
            background-size: cover;
            background-position: center;
            position: relative;
        }

        .carousel-caption-custom {
            position: absolute;
            bottom: 0;
            left: 0;
            right: 0;
            padding: 3rem;
            background: linear-gradient(to top, rgba(0,0,0,0.85), transparent);
            color: #fff;
            text-align: left;
        }

        .carousel-control-custom {
            position: absolute;
            top: 50%;
            transform: translateY(-50%);
            background-color: rgba(0,0,0,0.6);
            color: #fff;
            width: 50px;
            height: 50px;
            border-radius: 50%;
            display: flex;
            align-items: center;
            justify-content: center;
            cursor: pointer;
            transition: all 0.3s ease;
            border: none;
            z-index: 10;
        }

        .carousel-control-custom:hover {
            background-color: #ff4c29;
        }

        .carousel-indicator-custom {
            width: 12px;
            height: 12px;
            border-radius: 50%;
            background-color: rgba(255,255,255,0.4);
            cursor: pointer;
            transition: all 0.3s ease;
            border: none;
        }

        .carousel-indicator-custom.active {
            background-color: #ff4c29;
            transform: scale(1.2);
        }

        /* Photo Card Styles */
        .photo-card {
            position: relative;
            overflow: hidden;
            border-radius: 8px;
            background: #1f1f1f;
            border: 1px solid #2c2c2c;
            transition: transform 0.3s ease, box-shadow 0.3s ease;
            height: 350px;
        }

        .photo-card:hover {
            transform: translateY(-5px);
            box-shadow: 0 10px 25px rgba(0,0,0,0.5);
            border-color: #ff4c29;
        }

        .photo-card img {
            width: 100%;
            height: 100%;
            object-fit: cover;
            transition: transform 0.5s ease;
        }

        .photo-card:hover img {
            transform: scale(1.05);
        }

        .photo-card-overlay {
            position: absolute;
            bottom: 0;
            left: 0;
            right: 0;
            padding: 1.5rem;
            background: linear-gradient(to top, rgba(0,0,0,0.8), transparent);
            color: #fff;
            transform: translateY(100%);
            transition: transform 0.3s ease;
        }

        .photo-card:hover .photo-card-overlay {
            transform: translateY(0);
        }

        /* Service Card Styles */
        .service-card {
            border-radius: 12px;
            overflow: hidden;
            background: #181818;
            padding: 2rem;
            border: 1px solid #2c2c2c;
            transition: all 0.3s ease;
            color: #ccc;
        }

        .service-card:hover {
            border-color: #ff4c29;
            transform: translateY(-8px);
            box-shadow: 0 10px 25px rgba(0,0,0,0.5);
        }

        .service-icon {
            width: 64px;
            height: 64px;
            background-color: #ff4c29;
            border-radius: 50%;
            display: flex;
            align-items: center;
            justify-content: center;
            margin: 0 auto 1.5rem;
            color: #fff;
        }

        /* Button Styles */
        .btn-amber {
            background-color: #ff4c29;
            border-color: #ff4c29;
            color: #fff;
        }

        .btn-amber:hover {
            background-color: #e84325;
            border-color: #e84325;
            color: #fff;
        }

        .btn-outline-amber {
            border-color: #ff4c29;
            color: #ff4c29;
        }

        .btn-outline-amber:hover {
            background-color: #ff4c29;
            border-color: #ff4c29;
            color: #fff;
        }

        /* Background Sections */
        .bg-indigo {
            background: #181818 !important;
        }

        /* Section Spacing */
        .py-16 {
            padding-top: 6rem;
            padding-bottom: 6rem;
        }

        @media (max-width: 768px) {
            .hero-carousel,
            .carousel-item {
                height: 50vh;
            }

            .carousel-caption-custom {
                padding: 1.5rem;
            }
        }
    </style>
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <!-- Hero Carousel -->
    <div id="heroCarousel" class="carousel slide hero-carousel" data-bs-ride="carousel" data-bs-interval="5000">
        <div class="carousel-inner">
            <div class="carousel-item active" style="background-image: url('https://images.unsplash.com/photo-1542038784456-1ea8e935640e?ixlib=rb-4.0.3&auto=format&fit=crop&w=1950&q=80')">
                <div class="carousel-caption-custom">
                    <h2 class="display-4 fw-bold mb-3">Capture the Moment</h2>
                    <p class="lead mb-4">Explore our world-class photography services</p>
                </div>
            </div>
            <div class="carousel-item" style="background-image: url('https://images.unsplash.com/photo-1520390138845-fd2d229dd553?ixlib=rb-4.0.3&auto=format&fit=crop&w=1950&q=80')">
                <div class="carousel-caption-custom">
                    <h2 class="display-4 fw-bold mb-3">Artistic Vision</h2>
                    <p class="lead mb-4">Where creativity meets technical excellence</p>
                </div>
            </div>
            <div class="carousel-item" style="background-image: url('https://images.unsplash.com/photo-1554844453-7ea2a562a6c8?ixlib=rb-4.0.3&auto=format&fit=crop&w=1950&q=80')">
                <div class="carousel-caption-custom">
                    <h2 class="display-4 fw-bold mb-3">Timeless Memories</h2>
                    <p class="lead mb-4">Professional photography for every occasion</p>
                   
                </div>
            </div>
        </div>
        
        <!-- Custom Controls -->
        <button class="carousel-control-custom carousel-control-prev-custom" type="button" data-bs-target="#heroCarousel" data-bs-slide="prev">
            <i class="fas fa-chevron-left"></i>
        </button>
        <button class="carousel-control-custom carousel-control-next-custom" type="button" data-bs-target="#heroCarousel" data-bs-slide="next">
            <i class="fas fa-chevron-right"></i>
        </button>
        
        <!-- Custom Indicators -->
        <div class="carousel-indicators-custom">
            <button type="button" data-bs-target="#heroCarousel" data-bs-slide-to="0" class="carousel-indicator-custom active"></button>
            <button type="button" data-bs-target="#heroCarousel" data-bs-slide-to="1" class="carousel-indicator-custom"></button>
            <button type="button" data-bs-target="#heroCarousel" data-bs-slide-to="2" class="carousel-indicator-custom"></button>
        </div>
    </div>

    <!-- Photography Types Section -->
    <section class="py-16" style="background-color: #181818;">
        <div class="container">
            <div class="text-center mb-5">
                <h2 class="display-5 fw-bold mb-4">Explore Photography Types</h2>
                <p class="lead mx-auto" style="max-width: 600px;">Discover our diverse range of photography styles and find the perfect match for your vision and needs.</p>
            </div>
            
            <div class="row g-4">
                <!-- Photo Cards -->
                <div class="col-lg-4 col-md-6">
                    <div class="photo-card">
                        <img src="https://images.unsplash.com/photo-1531746020798-e6953c6e8e04?ixlib=rb-4.0.3&auto=format&fit=crop&w=1000&q=80" alt="Portrait Photography" class="img-fluid">
                        <div class="photo-card-overlay">
                            <h3 class="h4 fw-bold mb-2">Portrait Photography</h3>
                            <p class="mb-3">Capturing personality and emotion in a single frame.</p>
                        </div>
                    </div>
                </div>
                
                <div class="col-lg-4 col-md-6">
                    <div class="photo-card">
                        <img src="https://images.unsplash.com/photo-1506744038136-46273834b3fb?ixlib=rb-4.0.3&auto=format&fit=crop&w=1000&q=80" alt="Landscape Photography" class="img-fluid">
                        <div class="photo-card-overlay">
                            <h3 class="h4 fw-bold mb-2">Landscape Photography</h3>
                            <p class="mb-3">Breathtaking vistas and natural wonders in perfect light.</p>
                        </div>
                    </div>
                </div>
                
                <div class="col-lg-4 col-md-6">
                    <div class="photo-card">
                        <img src="https://images.unsplash.com/photo-1486325212027-8081e485255e?ixlib=rb-4.0.3&auto=format&fit=crop&w=1000&q=80" alt="Architecture Photography" class="img-fluid">
                        <div class="photo-card-overlay">
                            <h3 class="h4 fw-bold mb-2">Architecture Photography</h3>
                            <p class="mb-3">Showcasing the beauty and design of built environments.</p>
                        </div>
                    </div>
                </div>
                
                <div class="col-lg-4 col-md-6">
                    <div class="photo-card">
                        <img src="https://images.unsplash.com/photo-1511795409834-ef04bbd61622?ixlib=rb-4.0.3&auto=format&fit=crop&w=1000&q=80" alt="Event Photography" class="img-fluid">
                        <div class="photo-card-overlay">
                            <h3 class="h4 fw-bold mb-2">Event Photography</h3>
                            <p class="mb-3">Documenting special moments and celebrations.</p>
                        </div>
                    </div>
                </div>
                
                <div class="col-lg-4 col-md-6">
                    <div class="photo-card">
                        <img src="https://images.unsplash.com/photo-1550159930-40066082a4fc?ixlib=rb-4.0.3&auto=format&fit=crop&w=1000&q=80" alt="Macro Photography" class="img-fluid">
                        <div class="photo-card-overlay">
                            <h3 class="h4 fw-bold mb-2">Macro Photography</h3>
                            <p class="mb-3">Revealing the hidden details of our world up close.</p>
                        </div>
                    </div>
                </div>
                
                <div class="col-lg-4 col-md-6">
                    <div class="photo-card">
                        <img src="https://images.unsplash.com/photo-1515886657613-9f3515b0c78f?ixlib=rb-4.0.3&auto=format&fit=crop&w=1000&q=80" alt="Fashion Photography" class="img-fluid">
                        <div class="photo-card-overlay">
                            <h3 class="h4 fw-bold mb-2">Fashion Photography</h3>
                            <p class="mb-3">Showcasing style, design and beauty with artistic flair.</p>
                        </div>
                    </div>
                </div>
            </div>
        </div>
    </section>

    <!-- What We Do Section -->
    <section class="py-16 bg-indigo text-white">
        <div class="container">
            <div class="text-center mb-5">
                <h2 class="display-5 fw-bold mb-4">What We Do</h2>
                <p class="lead mx-auto" style="max-width: 600px;">Our comprehensive range of photography services designed to meet your every need.</p>
            </div>
            
            <div class="row g-4">
                <div class="col-lg-6 col-md-6">
                    <div class="service-card text-center">
                        <div class="service-icon">
                            <i class="fas fa-camera fs-4"></i>
                        </div>
                        <h3 class="h5 fw-bold mb-3">Wedding Photography</h3>
                        <p>Capture your special day with our experienced wedding photographers who know how to freeze love in time.</p>
                    </div>
                </div>
                
                <div class="col-lg-6 col-md-6">
                    <div class="service-card text-center">
                        <div class="service-icon">
                            <i class="fas fa-edit fs-4"></i>
                        </div>
                        <h3 class="h5 fw-bold mb-3">Event Photography</h3>
                        <p>From corporate events to private parties, we cover it all with professional-grade precision.</p>
                    </div>
                </div>
                
                <div class="col-lg-6 col-md-6">
                    <div class="service-card text-center">
                        <div class="service-icon">
                            <i class="fas fa-graduation-cap fs-4"></i>
                        </div>
                        <h3 class="h5 fw-bold mb-3">Fashion & Portraits</h3>
                        <p>Book fashion photographers or get personal portraits with lighting and angles that stand out.</p>
                    </div>
                </div>
                
                <div class="col-lg-6 col-md-6">
                    <div class="service-card text-center">
                        <div class="service-icon">
                            <i class="fas fa-drone fs-4"></i>
                        </div>
                        <h3 class="h5 fw-bold mb-3">Product Photography</h3>
                        <p>Professional product images that sell — perfect for your e-commerce or marketing needs.</p>
                    </div>
                </div>
            </div>
        </div>
    </section>

  <!-- Call to Action Section -->
    <section class="py-16" style="background-color: #181818;">
        <div class="container text-center text-white">
            <h2 class="display-5 fw-bold mb-4">Ready to Capture Your Story?</h2>
            <p class="lead mx-auto mb-5" style="max-width: 600px;">
                Let's work together to create stunning visuals that tell your unique story. Contact us today to discuss your photography needs.
            </p>
            <div class="d-flex flex-column flex-sm-row justify-content-center gap-3">
                <asp:Button ID="btnBookSession" runat="server" Text="Book a Session" 
                    CssClass="btn btn-amber btn-lg rounded-pill px-4" 
                    OnClick="btnBookSession_Click" />
                <asp:Button ID="btnContactUs" runat="server" Text="Contact Us" 
                    CssClass="btn btn-outline-amber btn-lg rounded-pill px-4" 
                    OnClick="btnContactUs_Click" />
            </div>
        </div>
    </section>

    <!-- Bootstrap JS -->
    <script src="https://cdn.jsdelivr.net/npm/bootstrap@5.3.0/dist/js/bootstrap.bundle.min.js"></script>
    
    <script>
        // Carousel auto-play pause on hover
        document.addEventListener('DOMContentLoaded', function () {
            const carousel = document.getElementById('heroCarousel');
            const bsCarousel = new bootstrap.Carousel(carousel);

            carousel.addEventListener('mouseenter', function () {
                bsCarousel.pause();
            });

            carousel.addEventListener('mouseleave', function () {
                bsCarousel.cycle();
            });
        });
    </script>
</asp:Content>