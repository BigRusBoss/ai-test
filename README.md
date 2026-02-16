# Doorway Page Generator

A sophisticated doorway page generator built in C# that combines features from PandoraBox and JakoDorgen PRO, updated for modern SEO requirements in 2026. This tool allows users to create SEO-optimized doorway pages by uploading WordPress templates and inserting dynamic content through macros.

## Features

- **Template Processing**: Upload and process WordPress templates with macro insertion capabilities
- **SEO Optimization**: Implements current SEO best practices for Google and Yandex
- **Content Generation**: Automated content creation with keyword integration
- **Keyword Research**: Tools for researching and managing target keywords
- **Schema Markup**: Automatic addition of structured data
- **Mobile Optimization**: Responsive design compliance
- **Performance Optimization**: Core Web Vitals considerations

## Architecture

The application consists of two main projects:

1. **DoorwayGenerator.Core**: Contains all business logic, models, and services
2. **DoorwayGenerator.UI**: Windows Forms UI for easy interaction

### Core Components

- `TemplateProcessor`: Handles WordPress template loading and macro processing
- `DoorwayGenerator`: Core generation engine
- `SEOOptimizer`: Implements modern SEO practices
- `KeywordResearcher`: Provides keyword research capabilities
- `ContentGenerator`: Creates dynamic content based on topics and keywords

### UI Features

- Template loading interface
- Content management system
- Keyword management
- Generation controls

## How to Use

1. Load a WordPress template via the Template tab
2. Define your content in the Content tab
3. Add relevant keywords in the Keywords tab
4. Click Generate in the Generation tab to create doorway pages

## Modern SEO Considerations

The generator implements several key SEO strategies for 2026:

- Semantic HTML structure
- Schema markup implementation
- Core Web Vitals optimization
- Mobile-first responsive design
- Content quality and originality measures
- Proper meta tag management
- URL structure optimization

## Requirements

- .NET 6.0 or later
- Windows OS (for UI components)

## Development Notes

The project uses:
- HtmlAgilityPack for HTML manipulation
- Newtonsoft.Json for JSON handling
- Windows Forms for the UI layer

## Legal Notice

Please ensure that your use of this software complies with search engine terms of service and local regulations regarding automated content generation and SEO practices.