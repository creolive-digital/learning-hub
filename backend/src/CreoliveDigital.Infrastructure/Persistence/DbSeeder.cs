using CreoliveDigital.Domain.Entities;
using CreoliveDigital.Domain.Enums;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace CreoliveDigital.Infrastructure.Persistence;

public static class DbSeeder
{
    public static async Task SeedAsync(
        AppDbContext context,
        UserManager<AppUser> userManager,
        RoleManager<IdentityRole> roleManager,
        ILogger logger)
    {
        await context.Database.MigrateAsync();

        // ── Roles ─────────────────────────────────────────────────────────────
        string[] roles = ["Admin", "Editor", "Contributor", "PremiumUser", "RegisteredUser"];
        foreach (var role in roles)
        {
            if (!await roleManager.RoleExistsAsync(role))
            {
                await roleManager.CreateAsync(new IdentityRole(role));
                logger.LogInformation("Created role: {Role}", role);
            }
        }

        // ── Admin user ────────────────────────────────────────────────────────
        const string adminEmail = "admin@creolive.digital";
        AppUser? adminUser = await userManager.FindByEmailAsync(adminEmail);
        if (adminUser is null)
        {
            adminUser = new AppUser
            {
                UserName = adminEmail,
                Email = adminEmail,
                FirstName = "Creolive",
                LastName = "Admin",
                Role = UserRole.Admin,
                IsEmailVerified = true,
                EmailConfirmed = true,
            };
            var result = await userManager.CreateAsync(adminUser, "Admin@12345!");
            if (result.Succeeded)
            {
                await userManager.AddToRoleAsync(adminUser, "Admin");
                logger.LogInformation("Seeded admin user: {Email}", adminEmail);
            }
            adminUser = await userManager.FindByEmailAsync(adminEmail);
        }

        // ── Sample contributor user ───────────────────────────────────────────
        const string contributorEmail = "writer@creolive.digital";
        AppUser? contributorUser = await userManager.FindByEmailAsync(contributorEmail);
        if (contributorUser is null)
        {
            contributorUser = new AppUser
            {
                UserName = contributorEmail,
                Email = contributorEmail,
                FirstName = "Kasun",
                LastName = "Perera",
                Bio = "Tech writer and web developer based in Colombo.",
                Role = UserRole.Contributor,
                IsEmailVerified = true,
                EmailConfirmed = true,
            };
            var result = await userManager.CreateAsync(contributorUser, "Writer@12345!");
            if (result.Succeeded)
                await userManager.AddToRoleAsync(contributorUser, "Contributor");
            contributorUser = await userManager.FindByEmailAsync(contributorEmail);
        }

        // ── Blog categories & tags ────────────────────────────────────────────
        if (!await context.BlogCategories.AnyAsync())
        {
            context.BlogCategories.AddRange(
                new BlogCategory { Name = "Technology",  Slug = "technology" },
                new BlogCategory { Name = "Programming", Slug = "programming" },
                new BlogCategory { Name = "Design",      Slug = "design" },
                new BlogCategory { Name = "Career",      Slug = "career" },
                new BlogCategory { Name = "Tutorial",    Slug = "tutorial" }
            );
            await context.SaveChangesAsync();
        }

        if (!await context.BlogTags.AnyAsync())
        {
            context.BlogTags.AddRange(
                new BlogTag { Name = "Angular",    Slug = "angular" },
                new BlogTag { Name = "ASP.NET",    Slug = "aspnet" },
                new BlogTag { Name = "JavaScript", Slug = "javascript" },
                new BlogTag { Name = "CSS",        Slug = "css" },
                new BlogTag { Name = "Beginners",  Slug = "beginners" },
                new BlogTag { Name = "Sinhala",    Slug = "sinhala" }
            );
            await context.SaveChangesAsync();
        }

        // ── Sample topics with lessons ────────────────────────────────────────
        if (!await context.Topics.AnyAsync())
        {
            var webTopic = new Topic
            {
                Title = "Introduction to Web Development",
                TitleSi = "වෙබ් සංවර්ධනයට හැඳින්වීම",
                Slug = "intro-web-development",
                Description = "Learn the fundamentals of HTML, CSS, and JavaScript to build your first website from scratch.",
                DescriptionSi = "ඔබේ පළමු වෙබ් අඩවිය ගොඩනඟා ගැනීමට HTML, CSS සහ JavaScript හි මූලික කරුණු ඉගෙන ගන්න.",
                IsPublished = true,
                Language = Language.Both,
                SortOrder = 1,
                Lessons =
                [
                    new Lesson
                    {
                        Title = "What is HTML?",
                        TitleSi = "HTML යනු කුමක්ද?",
                        Slug = "what-is-html",
                        Summary = "Understand the building blocks of every web page.",
                        Content = """
                            <h2>What is HTML?</h2>
                            <p>HTML (HyperText Markup Language) is the standard markup language for creating web pages.
                            It describes the structure of a web page using elements represented by tags.</p>
                            <h3>A Simple Example</h3>
                            <pre><code>&lt;!DOCTYPE html&gt;
                            &lt;html&gt;
                              &lt;head&gt;&lt;title&gt;My Page&lt;/title&gt;&lt;/head&gt;
                              &lt;body&gt;
                                &lt;h1&gt;Hello, World!&lt;/h1&gt;
                                &lt;p&gt;Welcome to my first web page.&lt;/p&gt;
                              &lt;/body&gt;
                            &lt;/html&gt;</code></pre>
                            <p>Every HTML document starts with a <code>&lt;!DOCTYPE html&gt;</code> declaration followed by the root <code>&lt;html&gt;</code> element.</p>
                            """,
                        ContentSi = "<h2>HTML යනු කුමක්ද?</h2><p>HTML යනු HyperText Markup Language හි කෙටි යෙදුමකි. එය වෙබ් පිටු නිර්මාණය කිරීමේ ප්‍රමිතික markup භාෂාවයි.</p>",
                        IsPublished = true,
                        IsPremium = false,
                        SortOrder = 1,
                        Language = Language.Both,
                        DurationMinutes = 10,
                    },
                    new Lesson
                    {
                        Title = "CSS Basics — Styling Your Page",
                        TitleSi = "CSS මූලික කරුණු — ඔබේ පිටුව සරසන්න",
                        Slug = "css-basics",
                        Summary = "Add colours, fonts, and layout to your HTML pages.",
                        Content = """
                            <h2>CSS Basics</h2>
                            <p>CSS (Cascading Style Sheets) is used to style and layout web pages.
                            You can change fonts, colours, spacing, and positioning of HTML elements.</p>
                            <h3>Selectors &amp; Properties</h3>
                            <pre><code>h1 {
                              color: #1F3FA0;
                              font-size: 2rem;
                              margin-bottom: 1rem;
                            }
                            p {
                              line-height: 1.6;
                              color: #334155;
                            }</code></pre>
                            <p>CSS rules consist of a <strong>selector</strong> targeting HTML elements and a <strong>declaration block</strong> with property–value pairs.</p>
                            """,
                        ContentSi = "<h2>CSS මූලික කරුණු</h2><p>CSS (Cascading Style Sheets) භාවිතා කරනු ලබන්නේ වෙබ් පිටු සැරසීම සහ පිරිසැලසුම සඳහාය.</p>",
                        IsPublished = true,
                        IsPremium = false,
                        SortOrder = 2,
                        Language = Language.Both,
                        DurationMinutes = 15,
                    },
                    new Lesson
                    {
                        Title = "JavaScript Fundamentals",
                        TitleSi = "JavaScript මූලික කරුණු",
                        Slug = "javascript-fundamentals",
                        Summary = "Make your pages interactive with JavaScript.",
                        Content = """
                            <h2>JavaScript Fundamentals</h2>
                            <p>JavaScript is the programming language of the web. It lets you add interactivity,
                            manipulate the DOM, and communicate with servers.</p>
                            <h3>Variables &amp; Functions</h3>
                            <pre><code>const greeting = 'Hello, World!';

                            function sayHello(name) {
                              return `Hello, ${name}!`;
                            }

                            console.log(sayHello('Kasun')); // Hello, Kasun!</code></pre>
                            """,
                        ContentSi = "<h2>JavaScript මූලික කරුණු</h2><p>JavaScript යනු වෙබයේ ක්‍රමලේඛන භාෂාවයි. එය ඔබට අන්තර්ක්‍රියාකාරීත්වය එකතු කිරීමට ඉඩ සලසයි.</p>",
                        IsPublished = true,
                        IsPremium = true,
                        SortOrder = 3,
                        Language = Language.Both,
                        DurationMinutes = 20,
                    },
                ],
            };

            var angularTopic = new Topic
            {
                Title = "Angular for Beginners",
                TitleSi = "ආරම්භකයන් සඳහා Angular",
                Slug = "angular-beginners",
                Description = "Build modern, scalable single-page applications using Angular 21 and TypeScript.",
                DescriptionSi = "Angular 21 සහ TypeScript භාවිතා කර නවීන single-page යෙදුම් ගොඩනගන්න.",
                IsPublished = true,
                Language = Language.EN,
                SortOrder = 2,
                Lessons =
                [
                    new Lesson
                    {
                        Title = "Setting Up Your Angular Project",
                        TitleSi = "ඔබේ Angular ව්‍යාපෘතිය සකසන්න",
                        Slug = "angular-project-setup",
                        Summary = "Install the Angular CLI and scaffold your first app.",
                        Content = """
                            <h2>Setting Up Angular</h2>
                            <p>To get started with Angular, you need Node.js and the Angular CLI installed.</p>
                            <h3>Install the CLI</h3>
                            <pre><code>npm install -g @angular/cli
                            ng new my-app --routing --style scss
                            cd my-app
                            ng serve</code></pre>
                            <p>Open <code>http://localhost:4200</code> to see your app running.</p>
                            """,
                        ContentSi = "<p>Angular සමඟ ආරම්භ කිරීමට Node.js සහ Angular CLI අවශ්‍ය වේ.</p>",
                        IsPublished = true,
                        IsPremium = false,
                        SortOrder = 1,
                        Language = Language.EN,
                        DurationMinutes = 12,
                    },
                    new Lesson
                    {
                        Title = "Components &amp; Data Binding",
                        TitleSi = "Components සහ Data Binding",
                        Slug = "angular-components-binding",
                        Summary = "Understand Angular components and how to bind data to templates.",
                        Content = """
                            <h2>Components &amp; Data Binding</h2>
                            <p>Every Angular app is a tree of components. Each component has a TypeScript class,
                            an HTML template, and optional CSS styles.</p>
                            <h3>Property Binding</h3>
                            <pre><code>// app.component.ts
                            title = 'Creolive Digital';
                            isLoading = false;</code></pre>
                            <pre><code>&lt;!-- app.component.html --&gt;
                            &lt;h1&gt;{{ title }}&lt;/h1&gt;
                            &lt;app-spinner *ngIf="isLoading"&gt;&lt;/app-spinner&gt;</code></pre>
                            """,
                        ContentSi = "<p>සෑම Angular යෙදුමක්ම component ගසකින් සමන්විත වේ.</p>",
                        IsPublished = true,
                        IsPremium = true,
                        SortOrder = 2,
                        Language = Language.EN,
                        DurationMinutes = 18,
                    },
                ],
            };

            var dotnetTopic = new Topic
            {
                Title = "ASP.NET Core Web API",
                TitleSi = "ASP.NET Core Web API",
                Slug = "aspnet-core-web-api",
                Description = "Build robust REST APIs using ASP.NET Core 10 with Clean Architecture.",
                DescriptionSi = "Clean Architecture සමඟ ASP.NET Core 10 භාවිතා කර REST API ගොඩනගන්න.",
                IsPublished = true,
                Language = Language.EN,
                SortOrder = 3,
                Lessons =
                [
                    new Lesson
                    {
                        Title = "REST API Concepts",
                        TitleSi = "REST API සංකල්ප",
                        Slug = "rest-api-concepts",
                        Summary = "Understand HTTP verbs, status codes, and RESTful design.",
                        Content = """
                            <h2>REST API Concepts</h2>
                            <p>REST (Representational State Transfer) is an architectural style for designing networked applications.
                            A RESTful API uses HTTP requests to perform CRUD operations.</p>
                            <h3>HTTP Verbs</h3>
                            <ul>
                              <li><strong>GET</strong> — Retrieve a resource</li>
                              <li><strong>POST</strong> — Create a new resource</li>
                              <li><strong>PUT/PATCH</strong> — Update a resource</li>
                              <li><strong>DELETE</strong> — Remove a resource</li>
                            </ul>
                            """,
                        ContentSi = "<p>REST යනු networked යෙදුම් නිර්මාණය සඳහා architectural style එකකි.</p>",
                        IsPublished = true,
                        IsPremium = false,
                        SortOrder = 1,
                        Language = Language.EN,
                        DurationMinutes = 10,
                    },
                ],
            };

            context.Topics.AddRange(webTopic, angularTopic, dotnetTopic);
            await context.SaveChangesAsync();
            logger.LogInformation("Seeded topics and lessons");
        }

        // ── Sample blog posts ─────────────────────────────────────────────────
        if (!await context.BlogPosts.AnyAsync() && adminUser is not null)
        {
            var tech = await context.BlogCategories.FirstOrDefaultAsync(c => c.Slug == "technology");
            var prog = await context.BlogCategories.FirstOrDefaultAsync(c => c.Slug == "programming");
            var tutorial = await context.BlogCategories.FirstOrDefaultAsync(c => c.Slug == "tutorial");
            var tagAngular = await context.BlogTags.FirstOrDefaultAsync(t => t.Slug == "angular");
            var tagJs = await context.BlogTags.FirstOrDefaultAsync(t => t.Slug == "javascript");
            var tagBeginners = await context.BlogTags.FirstOrDefaultAsync(t => t.Slug == "beginners");
            var tagCss = await context.BlogTags.FirstOrDefaultAsync(t => t.Slug == "css");

            var authorId = contributorUser?.Id ?? adminUser.Id;

            context.BlogPosts.AddRange(
                new BlogPost
                {
                    AuthorId = adminUser.Id,
                    Title = "Welcome to Creolive Digital",
                    Slug = "welcome-to-creolive-digital",
                    Excerpt = "Creolive Digital is your go-to platform for learning web development in both English and Sinhala.",
                    Content = """
                        <h2>Welcome to Creolive Digital!</h2>
                        <p>We are thrilled to launch Creolive Digital — a bilingual learning platform designed for Sri Lankan developers
                        who want to learn modern web technologies in both English and Sinhala.</p>
                        <h3>What We Offer</h3>
                        <ul>
                          <li>📚 Structured learning topics with step-by-step lessons</li>
                          <li>📝 Blog posts covering latest trends in web development</li>
                          <li>🛠️ Browser-based tools you can use right now</li>
                          <li>🌐 Bilingual content — English and Sinhala</li>
                        </ul>
                        <p>Whether you are a beginner just starting out or an experienced developer looking to sharpen your skills,
                        Creolive Digital has something for you.</p>
                        <h3>Get Started</h3>
                        <p>Browse our <a href="/learn">learning topics</a>, read our <a href="/blog">blog</a>,
                        or try out our <a href="/tools">browser tools</a> today!</p>
                        """,
                    Status = BlogStatus.Published,
                    Language = Language.EN,
                    PublishedAt = DateTime.UtcNow.AddDays(-10),
                    ViewCount = 245,
                    Categories = tech is not null ? [tech] : [],
                },
                new BlogPost
                {
                    AuthorId = authorId,
                    Title = "Getting Started with Angular 21",
                    Slug = "getting-started-angular-21",
                    Excerpt = "Angular 21 brings exciting new features. In this post we explore what's new and how to upgrade your project.",
                    Content = """
                        <h2>Angular 21 — What's New?</h2>
                        <p>Angular 21 continues the framework's evolution with improved performance, better developer experience,
                        and full alignment with modern web standards.</p>
                        <h3>Key Features</h3>
                        <ul>
                          <li><strong>Standalone components</strong> are now the default</li>
                          <li><strong>Signals-based reactivity</strong> is production-ready</li>
                          <li><strong>Deferred loading</strong> with <code>@defer</code> blocks</li>
                          <li><strong>Built-in control flow</strong> with <code>@if</code>, <code>@for</code>, <code>@switch</code></li>
                        </ul>
                        <h3>Upgrading Your Project</h3>
                        <pre><code>ng update @angular/core @angular/cli</code></pre>
                        <p>The Angular update command will handle most migrations automatically.
                        Always review the migration guide for breaking changes.</p>
                        """,
                    Status = BlogStatus.Published,
                    Language = Language.EN,
                    PublishedAt = DateTime.UtcNow.AddDays(-7),
                    ViewCount = 312,
                    Categories = prog is not null ? [prog] : [],
                    Tags = tagAngular is not null ? [tagAngular] : [],
                },
                new BlogPost
                {
                    AuthorId = authorId,
                    Title = "10 CSS Tips Every Developer Should Know",
                    Slug = "10-css-tips-developers",
                    Excerpt = "From custom properties to container queries — here are 10 CSS techniques that will level up your styling game.",
                    Content = """
                        <h2>10 CSS Tips Every Developer Should Know</h2>
                        <p>CSS has come a long way. These tips will help you write cleaner, more maintainable styles.</p>
                        <h3>1. Use CSS Custom Properties</h3>
                        <pre><code>:root {
                          --color-primary: #1F3FA0;
                          --spacing-md: 1rem;
                        }

                        .button {
                          background: var(--color-primary);
                          padding: var(--spacing-md);
                        }</code></pre>
                        <h3>2. Embrace CSS Grid</h3>
                        <pre><code>.layout {
                          display: grid;
                          grid-template-columns: repeat(auto-fit, minmax(280px, 1fr));
                          gap: 1.5rem;
                        }</code></pre>
                        <h3>3. Use :is() and :where() selectors</h3>
                        <p>These pseudo-classes reduce repetition in your CSS selectors.</p>
                        <pre><code>:is(h1, h2, h3) { line-height: 1.25; }
                        :where(ul, ol) { padding-left: 1.5rem; }</code></pre>
                        """,
                    Status = BlogStatus.Published,
                    Language = Language.EN,
                    PublishedAt = DateTime.UtcNow.AddDays(-4),
                    ViewCount = 189,
                    Categories = tutorial is not null ? [tutorial] : [],
                    Tags = tagCss is not null && tagBeginners is not null ? [tagCss, tagBeginners] : [],
                },
                new BlogPost
                {
                    AuthorId = authorId,
                    Title = "JavaScript Promises vs Async/Await — Explained Simply",
                    Slug = "javascript-promises-vs-async-await",
                    Excerpt = "Asynchronous JavaScript can be confusing. Let's break down Promises and async/await with clear examples.",
                    Content = """
                        <h2>JavaScript Promises vs Async/Await</h2>
                        <p>Handling asynchronous operations is one of the most important skills in JavaScript.
                        Both Promises and async/await are built on the same foundation — let's understand each.</p>
                        <h3>Promises</h3>
                        <pre><code>fetch('/api/users')
                          .then(response => response.json())
                          .then(data => console.log(data))
                          .catch(error => console.error(error));</code></pre>
                        <h3>Async/Await</h3>
                        <pre><code>async function getUsers() {
                          try {
                            const response = await fetch('/api/users');
                            const data = await response.json();
                            console.log(data);
                          } catch (error) {
                            console.error(error);
                          }
                        }</code></pre>
                        <p>Async/await is syntactic sugar over Promises — it makes asynchronous code read like synchronous code.</p>
                        """,
                    Status = BlogStatus.Published,
                    Language = Language.EN,
                    PublishedAt = DateTime.UtcNow.AddDays(-2),
                    ViewCount = 421,
                    Categories = prog is not null ? [prog] : [],
                    Tags = tagJs is not null && tagBeginners is not null ? [tagJs, tagBeginners] : [],
                },
                new BlogPost
                {
                    AuthorId = adminUser.Id,
                    Title = "Angular ඉගෙන ගනිමු — ආරම්භකයන් සඳහා",
                    Slug = "angular-sinhala-beginners",
                    Excerpt = "Angular යනු කුමක්ද? සිංහලෙන් Angular ඉගෙන ගන්නේ කෙසේද? මෙම ලිපිය ඔබ සඳහාය.",
                    Content = """
                        <h2>Angular ඉගෙන ගනිමු</h2>
                        <p>Angular යනු Google විසින් නිර්මාණය කරන ලද open-source web application framework එකකි.
                        එය TypeScript භාවිතා කරන අතර, component-based architecture ක්‍රමය අනුගමනය කරයි.</p>
                        <h3>Angular ඇයි ඉගෙන ගන්නේ?</h3>
                        <ul>
                          <li>✅ Enterprise-grade applications සඳහා සුදුසු</li>
                          <li>✅ Strong typing සමඟ TypeScript</li>
                          <li>✅ විශාල community සහ documentation</li>
                          <li>✅ Google support</li>
                        </ul>
                        <h3>ඔබේ පළමු Angular Component</h3>
                        <pre><code>@Component({
                          selector: 'app-hello',
                          template: '&lt;h1&gt;ආයුබෝවන්, {{ name }}!&lt;/h1&gt;',
                        })
                        export class HelloComponent {
                          name = 'ශ්‍රී ලාංකිකයා';
                        }</code></pre>
                        """,
                    Status = BlogStatus.Published,
                    Language = Language.SI,
                    PublishedAt = DateTime.UtcNow.AddDays(-1),
                    ViewCount = 98,
                    Categories = prog is not null ? [prog] : [],
                    Tags = tagAngular is not null ? [tagAngular] : [],
                }
            );
            await context.SaveChangesAsync();
            logger.LogInformation("Seeded sample blog posts");
        }

        // ── Sample tools ──────────────────────────────────────────────────────
        if (!await context.Tools.AnyAsync())
        {
            context.Tools.AddRange(
                new Tool
                {
                    Name = "Text Replacer",
                    Slug = "text-replacer",
                    Description = "Find and replace text in bulk. Paste your content, define rules, and transform instantly.",
                    IsPublished = true,
                    IsFeatured = true,
                    SortOrder = 1,
                },
                new Tool
                {
                    Name = "Image Resizer",
                    Slug = "image-resizer",
                    Description = "Resize images in your browser. No upload, no server — 100% private.",
                    IsPublished = true,
                    IsFeatured = true,
                    SortOrder = 2,
                },
                new Tool
                {
                    Name = "Mind Relaxing",
                    Slug = "mind-relaxing",
                    Description = "Take a break with animated visuals and a breathing timer to help you refocus.",
                    IsPublished = true,
                    IsFeatured = true,
                    SortOrder = 3,
                },
                new Tool
                {
                    Name = "Word Counter",
                    Slug = "word-counter",
                    Description = "Count words, characters, sentences, and reading time instantly as you type.",
                    IsPublished = true,
                    IsFeatured = false,
                    SortOrder = 4,
                },
                new Tool
                {
                    Name = "JSON Formatter",
                    Slug = "json-formatter",
                    Description = "Paste raw JSON and get it beautifully formatted and validated in one click.",
                    IsPublished = true,
                    IsFeatured = false,
                    SortOrder = 5,
                }
            );
            await context.SaveChangesAsync();
            logger.LogInformation("Seeded sample tools");
        }
    }
}
