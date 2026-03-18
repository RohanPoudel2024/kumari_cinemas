<%@ Page Title="Kumari Cinemas - Book Your Movie Tickets Online" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="Index.aspx.cs" Inherits="kkcinema.Index" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">

    <!-- â•â• HERO â•â• -->
    <section class="ck-hero">
        <div class="ck-hero-overlay"></div>
        <div class="container ck-hero-content">
            <p class="ck-hero-eyebrow">Nepal's #1 Cinema Platform</p>
            <h1 class="ck-hero-title">Your Story<br/><span>Starts Here</span></h1>
            <p class="ck-hero-sub">Browse the latest movies, pick your seat, and book tickets online in seconds.</p>
            <div class="ck-hero-actions">
                <a href="ComplexForms/BrowseMovies.aspx" class="btn btn-gold btn-lg px-5 py-3">Book Tickets Now</a>
                <a href="ComplexForms/BrowseMovies.aspx" class="btn btn-outline-gold btn-lg px-5 py-3 ms-3"><i class="bi bi-grid-3x3-gap-fill me-2"></i>Browse All</a>
            </div>
        </div>
    </section>

    <!-- â•â• STATS TICKER â•â• -->
    <div class="ck-stats-bar">
        <div class="container">
            <div class="row text-center py-3">
                <div class="col-6 col-md-3 ck-stat-item">
                    <div class="ck-stat-num"><asp:Label ID="lblTheaterCount" runat="server" Text="0" /></div>
                    <div class="ck-stat-label">Cinema Halls</div>
                </div>
                <div class="col-6 col-md-3 ck-stat-item">
                    <div class="ck-stat-num"><asp:Label ID="lblMovieCount" runat="server" Text="0" /></div>
                    <div class="ck-stat-label">Movies Available</div>
                </div>
                <div class="col-6 col-md-3 ck-stat-item">
                    <div class="ck-stat-num"><asp:Label ID="lblShowtimeCount" runat="server" Text="0" /></div>
                    <div class="ck-stat-label">Upcoming Shows</div>
                </div>
                <div class="col-6 col-md-3 ck-stat-item">
                    <div class="ck-stat-num"><asp:Label ID="lblTicketCount" runat="server" Text="0" /></div>
                    <div class="ck-stat-label">Tickets This Month</div>
                </div>
            </div>
        </div>
    </div>

    <!-- â•â• NOW SHOWING â•â• -->
    <section class="container py-5">
        <div class="text-center mb-2">
            <h2 class="section-title">Now <span>Showing</span></h2>
            <div class="divider-gold"></div>
            <p class="section-sub">Fresh releases â€” book your seat before it sells out</p>
        </div>

        <asp:Panel ID="pnlLoading" runat="server" Visible="true" CssClass="text-center py-4">
            <p style="color:#666;">Loading movies&hellip;</p>
        </asp:Panel>

        <div class="row g-4" id="moviesGrid">
            <asp:Repeater ID="rptFeaturedMovies" runat="server">
                <ItemTemplate>
                    <div class="col-6 col-md-4 col-lg-3">
                        <div class="ck-movie-card">
                            <div class="ck-movie-poster">
                                <div class="ck-poster-placeholder"><i class="bi bi-film" style="font-size:2.5rem;color:var(--gold);"></i></div>
                                <div class="ck-movie-genre-badge"><%# Eval("genre") %></div>
                            </div>
                            <div class="ck-movie-body">
                                <h5 class="ck-movie-title"><%# Eval("title") %></h5>
                                <p class="ck-movie-meta">
                                    <%# Eval("language") %> &nbsp;&bull;&nbsp; <%# Eval("duration") %> min
                                </p>
                                <a href='ComplexForms/MovieDetail.aspx?id=<%# Eval("movie_id") %>' class="btn btn-gold w-100 btn-sm mt-2">
                                    View &amp; Book
                                </a>
                            </div>
                        </div>
                    </div>
                </ItemTemplate>
            </asp:Repeater>
        </div>

        <div class="text-center mt-5">
            <a href="ComplexForms/BrowseMovies.aspx" class="btn btn-outline-gold px-5">See All Movies</a>
        </div>
    </section>

    <!-- â•â• HOW IT WORKS â•â• -->
    <section class="ck-how-section py-6">
        <div class="container">
            <div class="text-center mb-2">
                <h2 class="section-title">How It <span>Works</span></h2>
                <div class="divider-gold"></div>
            </div>
            <div class="row g-4 mt-2">
                <div class="col-md-4">
                    <div class="ck-step-card text-center">
                        <div class="ck-step-icon"><i class="bi bi-collection-play-fill"></i></div>
                        <div class="ck-step-num">01</div>
                        <h5>Choose a Movie</h5>
                        <p>Browse our full catalogue of the latest movies across all genres and languages.</p>
                    </div>
                </div>
                <div class="col-md-4">
                    <div class="ck-step-card text-center">
                        <div class="ck-step-icon"><i class="bi bi-clock-history"></i></div>
                        <div class="ck-step-num">02</div>
                        <h5>Pick Your Showtime</h5>
                        <p>Select your preferred theater, hall, date and time that suits your schedule.</p>
                    </div>
                </div>
                <div class="col-md-4">
                    <div class="ck-step-card text-center">
                        <div class="ck-step-icon"><i class="bi bi-ticket-perforated-fill"></i></div>
                        <div class="ck-step-num">03</div>
                        <h5>Book &amp; Enjoy</h5>
                        <p>Confirm your booking, pay securely, and enjoy the ultimate cinema experience.</p>
                    </div>
                </div>
            </div>
        </div>
    </section>

    <!-- â•â• LOCATIONS â•â• -->
    <section class="container py-5">
        <div class="text-center mb-2">
            <h2 class="section-title">Our <span>Locations</span></h2>
            <div class="divider-gold"></div>
            <p class="section-sub">Find a Kumari Cinemas near you</p>
        </div>
        <div class="row g-4">
            <asp:Repeater ID="rptLocations" runat="server">
                <ItemTemplate>
                    <div class="col-md-4 col-sm-6">
                        <div class="ck-card p-4">
                            <div class="d-flex align-items-center mb-3">
                                <i class="bi bi-building" style="font-size:1.8rem;color:var(--gold);margin-right:12px;"></i>
                                <h5 class="mb-0 text-white fw-bold"><%# Eval("theater_name") %></h5>
                            </div>
                            <p class="mb-1" style="color:#aaa;"><i class="bi bi-geo-alt-fill me-1" style="color:var(--gold);"></i><%# Eval("city_location") %></p>
                            <p class="mb-3" style="color:#aaa;"><i class="bi bi-telephone-fill me-1" style="color:var(--gold);"></i><%# Eval("contact_no") %></p>
                            <a href='ComplexForms/BrowseMovies.aspx' class="btn btn-outline-gold btn-sm w-100">View Movies</a>
                        </div>
                    </div>
                </ItemTemplate>
            </asp:Repeater>
        </div>
    </section>

    <!-- â•â• CTA BANNER â•â• -->
    <section class="ck-cta-banner">
        <div class="container text-center">
            <h2 style="font-size:2.2rem;font-weight:800;color:#fff;">Ready for your next movie night?</h2>
            <p style="color:#bbb;margin:16px auto 32px;max-width:520px;">Create a free account and book tickets in under a minute. No queues, no hassle.</p>
            <a href="Signup.aspx" class="btn btn-gold btn-lg px-5 py-3 me-3">Create Free Account</a>
            <a href="ComplexForms/BrowseMovies.aspx" class="btn btn-outline-gold btn-lg px-5 py-3">Browse Movies</a>
        </div>
    </section>

    <style>
        /* â”€â”€ HERO â”€â”€ */
        .ck-hero {
            position: relative;
            min-height: 520px;
            display: flex;
            align-items: center;
            background: url('') center/cover no-repeat, #0d0d0d;
            background-image: linear-gradient(135deg, #0d0d0d 0%, #1a0a00 50%, #0d0d0d 100%);
            overflow: hidden;
        }
        .ck-hero::before {
            content: '';
            position: absolute;
            inset: 0;
            background: radial-gradient(ellipse at 60% 50%, rgba(245,197,24,.08) 0%, transparent 70%);
        }
        .ck-hero-overlay {
            position: absolute; inset: 0;
            background: linear-gradient(to right, rgba(0,0,0,.85) 0%, rgba(0,0,0,.4) 100%);
        }
        .ck-hero-content {
            position: relative;
            z-index: 2;
            padding: 80px 0;
        }
        .ck-hero-eyebrow {
            color: var(--gold);
            font-size: .85rem;
            font-weight: 700;
            letter-spacing: 2px;
            text-transform: uppercase;
            margin-bottom: 16px;
        }
        .ck-hero-title {
            font-size: clamp(2.4rem, 5vw, 4rem);
            font-weight: 900;
            color: #fff;
            line-height: 1.1;
            margin-bottom: 20px;
        }
        .ck-hero-title span { color: var(--gold); }
        .ck-hero-sub {
            color: #bbb;
            font-size: 1.1rem;
            max-width: 480px;
            margin-bottom: 36px;
        }

        /* â”€â”€ STATS BAR â”€â”€ */
        .ck-stats-bar {
            background: #111;
            border-top: 1px solid #222;
            border-bottom: 1px solid #222;
        }
        .ck-stat-item { border-right: 1px solid #222; }
        .ck-stat-item:last-child { border-right: none; }
        .ck-stat-num { font-size: 2rem; font-weight: 900; color: var(--gold); }
        .ck-stat-label { font-size: .8rem; color: #888; text-transform: uppercase; letter-spacing: 1px; }

        /* â”€â”€ MOVIE CARDS â”€â”€ */
        .ck-movie-card {
            background: #141414;
            border: 1px solid #222;
            border-radius: 8px;
            overflow: hidden;
            transition: transform .25s, border-color .25s;
        }
        .ck-movie-card:hover { transform: translateY(-6px); border-color: var(--gold); }
        .ck-movie-poster {
            position: relative;
            background: linear-gradient(135deg, #1a1a1a, #222);
            height: 220px;
            display: flex; align-items: center; justify-content: center;
        }
        .ck-poster-placeholder { font-size: 4rem; opacity: .4; }
        .ck-movie-genre-badge {
            position: absolute; top: 10px; left: 10px;
            background: var(--gold); color: #111;
            font-size: .7rem; font-weight: 700;
            padding: 3px 10px; border-radius: 20px;
            text-transform: uppercase; letter-spacing: .5px;
        }
        .ck-movie-body { padding: 16px; }
        .ck-movie-title { color: #fff; font-weight: 700; font-size: 1rem; margin-bottom: 6px; }
        .ck-movie-meta { color: #888; font-size: .82rem; margin-bottom: 4px; }

        /* â”€â”€ HOW IT WORKS â”€â”€ */
        .ck-how-section { background: #0d0d0d; }
        .py-6 { padding-top: 4rem !important; padding-bottom: 4rem !important; }
        .ck-step-card {
            background: #141414;
            border: 1px solid #222;
            border-radius: 10px;
            padding: 36px 24px;
            transition: border-color .25s;
        }
        .ck-step-card:hover { border-color: var(--gold); }
        .ck-step-icon { font-size: 2.5rem; margin-bottom: 12px; }
        .ck-step-num {
            font-size: .8rem; font-weight: 800; color: var(--gold);
            letter-spacing: 2px; text-transform: uppercase; margin-bottom: 12px;
        }
        .ck-step-card h5 { color: #fff; font-weight: 700; margin-bottom: 10px; }
        .ck-step-card p { color: #888; font-size: .9rem; }

        /* â”€â”€ CTA BANNER â”€â”€ */
        .ck-cta-banner {
            background: linear-gradient(135deg, #1a0f00 0%, #0a0a0a 100%);
            border-top: 1px solid #2a2a2a;
            border-bottom: 1px solid #2a2a2a;
            padding: 72px 0;
        }
    </style>
</asp:Content>
