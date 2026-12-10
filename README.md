# SmartMall -- GCC SmartMall Intelligent Mall Management & Navigation System

SmartMall is an intelligent mall assistance platform designed for
**Galle City Centre (GCC)**. It brings mall discovery, indoor
navigation, parking assistance, promotions, facilities information, and
AI-powered customer support into one integrated system.

The platform is designed around three main user-facing experiences:

-   **Self-service kiosk** for visitors inside the mall.
-   **Mobile application** for visitors who want mall information and
    navigation on their phones.
-   **AI SmartMall Assistant** for conversational answers about shops,
    dining, facilities, mall information, promotions, and mall policies.

> **Project status:** Core API, kiosk integration, database-backed
> retrieval tools, and the initial hybrid RAG workflow have been
> implemented and tested. Some capabilities, including the complete
> mobile experience and 3D indoor-map experience, may still be under
> development.

------------------------------------------------------------------------

## Table of Contents

-   [Project Overview](#project-overview)
-   [Key Features](#key-features)
-   [System Architecture](#system-architecture)
-   [Technology Stack](#technology-stack)
-   [Repository Structure](#repository-structure)
-   [How the Main Features Work](#how-the-main-features-work)
-   [Getting Started](#getting-started)
-   [Configuration](#configuration)
-   [API Overview](#api-overview)
-   [Indoor Map and Navigation](#indoor-map-and-navigation)
-   [AI SmartMall Assistant](#ai-smartmall-assistant)
-   [Development Workflow](#development-workflow)
-   [Future Enhancements](#future-enhancements)

------------------------------------------------------------------------

## Project Overview

Visitors in a large shopping mall may have difficulty finding stores,
restaurants, facilities, events, parking areas, or important mall
information. SmartMall aims to make these tasks easier through a unified
digital platform.

The system combines:

1.  A **.NET backend API** that exposes mall data and application
    services.
2.  A **kiosk application** that provides an interactive self-service
    experience.
3.  A **mobile frontend** for visitor access.
4.  A **Python AI service** that uses database tools and
    retrieval-augmented generation (RAG) to answer visitor questions.
5.  Indoor-map assets and routing data to support navigation inside the
    mall.

------------------------------------------------------------------------

## Key Features

### 1. Shops and Stores

-   Search for shops by name, category, or keyword.
-   View shop details, floor, and unit number.
-   Discover where a shop is located inside the mall.
-   Navigate to a selected shop.

### 2. Food and Dining

-   Discover restaurants, cafés, and food outlets.
-   Search dining options.
-   View outlet location details.
-   Navigate to a selected food or dining outlet.

### 3. Entertainment

-   Discover entertainment options and attractions.
-   View relevant location and listing information.
-   Find entertainment destinations inside the mall.

### 4. Parking

-   Access parking information.
-   View parking zones and available capacity where data is provided.
-   Check parking rates.
-   Support a **Find My Car** workflow to help visitors locate their
    parked vehicle.

### 5. Facilities and Services

-   Find facilities such as ATMs and other visitor services.
-   View the relevant floor and location.
-   Navigate to a selected facility.

### 6. Mall Information

-   Access general mall information and visitor guidance.
-   Retrieve relevant information from the mall knowledge base.
-   Find answers to common questions about the mall.

### 7. SmartMall AI Chatbot

-   Ask questions using natural language.
-   Retrieve structured information from the mall database.
-   Search relevant mall documents using hybrid retrieval.
-   Generate answers using an LLM with retrieved context.
-   Support questions about shops, dining, facilities, promotions,
    entertainment, parking, and mall policies, depending on available
    data.

### 8. Promotions

-   Discover available promotions and offers.
-   Retrieve promotion details from the mall data source.
-   Search offers using natural-language questions through the
    assistant.

### 9. Indoor Navigation

-   Search for a destination and request directions.
-   Use mall map nodes and route information to calculate a path.
-   Support QR-based destination handoff where configured.
-   Prepare 2D/3D map assets for an interactive kiosk navigation
    experience.

------------------------------------------------------------------------

## System Architecture

``` text
                         SMARTMALL PLATFORM
                                  |
             +--------------------+--------------------+
             |                    |                    |
        Kiosk Application    Mobile Application   AI Assistant UI
             |                    |                    |
             +--------------------+--------------------+
                                  |
                         SmartMall .NET API
                                  |
              +-------------------+-------------------+
              |                   |                   |
         Mall Services       Search & Map         Data Access
              |               Services                |
              +-------------------+-------------------+
                                  |
                         PostgreSQL Database
                                  |
                    Mall operational information
                                  |
                    +-------------+-------------+
                    |                           |
              Python AI API                Map / Route Data
                    |
             AI Orchestrator
                    |
        +-----------+-------------------+
        |           |                   |
   DB Search    Hybrid RAG          LLM Answer
     Tools      Retrieval            Generation
                    |
             Pinecone Vector Index
                    |
          Mall policies, guides,
          mall information and security docs
```

### Main Components

  -----------------------------------------------------------------------
  Component                           Responsibility
  ----------------------------------- -----------------------------------
  SmartMall.API                       ASP.NET Core Web API for mall
                                      services and application data

  SmartMall.Kiosk                     Windows kiosk application for
                                      visitors

  smartmall-mobile                    Mobile frontend for visitor access

  GCC-SmartMall-RAG                   Python AI backend, orchestration,
                                      database tools, and document
                                      retrieval

  PostgreSQL / Supabase               Stores structured mall information

  Pinecone                            Stores and retrieves embedded mall
                                      knowledge documents

  Indoor map assets                   Support map rendering and indoor
                                      route visualization
  -----------------------------------------------------------------------

------------------------------------------------------------------------

## Technology Stack

### Backend and Applications

-   C#
-   ASP.NET Core Web API
-   Entity Framework Core
-   .NET
-   WPF / XAML
-   WebView2 (for embedded web-based map experiences, where configured)
-   React
-   Vite
-   Tailwind CSS

### AI and Retrieval

-   Python
-   FastAPI
-   LangChain
-   LangChain OpenAI integration
-   OpenAI chat and embedding models
-   Pinecone
-   Hybrid retrieval using semantic search and BM25
-   Reciprocal Rank Fusion (RRF)

### Data and Tools

-   PostgreSQL
-   Supabase
-   Entity Framework Core / Npgsql
-   Git and GitHub
-   Postman or Bruno for API testing

------------------------------------------------------------------------

## Repository Structure

The following is the intended high-level layout. Exact folders may
differ as the project evolves.

``` text
SmartMall/
│
├── SmartMall.API/
│   ├── Controllers/
│   ├── Data/
│   ├── Models/
│   ├── DTOs/
│   ├── Services/
│   └── Program.cs
│
├── SmartMall.Kiosk/
│   ├── Views/
│   ├── ViewModels/
│   ├── Assets/
│   └── App.xaml
│
├── smartmall-mobile/
│   ├── src/
│   ├── public/
│   └── package.json
│
├── GCC-SmartMall-RAG/
│   ├── app/
│   │   ├── rag/
│   │   ├── tools/
│   │   └── ...
│   ├── requirements.txt
│   └── ...
│
└── README.md
```

------------------------------------------------------------------------

## How the Main Features Work

### Search

1.  A visitor enters a search term in the kiosk or mobile interface.
2.  The frontend sends the query to the SmartMall API.
3.  The API searches the relevant mall data.
4.  Matching results are returned with details such as category, floor,
    unit number, image, and map-node information where available.
5.  The visitor can select a result and continue to its details or
    navigation.

Example search endpoints:

``` http
GET /api/Search?q=samsung
GET /api/Search/suggestions?q=sam
```

### Indoor Navigation

1.  The visitor selects a destination.
2.  The application identifies the destination map node.
3.  The route service receives the start and destination node IDs.
4.  The service calculates a route using the configured map graph.
5.  The frontend displays the route and destination information.

Example route endpoint:

``` http
GET /api/Map/route?startId={startNodeId}&destNode={destinationNodeId}
```

### Promotions and Mall Data

The application retrieves structured information from the database
through API services or the AI service's database search tools. Results
depend on the records available in the database.

### AI Question Answering

1.  A visitor submits a question.
2.  The Python AI API receives the question.
3.  The orchestrator determines which data or retrieval tools are
    relevant.
4.  Structured database tools and/or document retrieval are used.
5.  Retrieved information is supplied to the language model.
6.  The generated answer is returned to the application.

------------------------------------------------------------------------

## Getting Started

### Prerequisites

Install the tools required for the components you intend to run:

-   .NET SDK compatible with the solution's target framework
-   Visual Studio or Visual Studio Code
-   Python 3.13 (or the version configured for the AI service)
-   Node.js and npm
-   PostgreSQL / Supabase access
-   Pinecone account and index for document retrieval
-   Required API keys

### 1. Clone the Repository

``` bash
git clone <YOUR_REPOSITORY_URL>
cd SmartMall
```

Replace `<YOUR_REPOSITORY_URL>` with the actual repository URL.

### 2. Run the .NET API

Open the solution or API project and restore dependencies:

``` bash
dotnet restore
dotnet build
dotnet run --project SmartMall.API
```

Use the launch profile configured in the project. The API's actual URL
and port may differ between development environments.

### 3. Run the Kiosk Application

Open the kiosk project in Visual Studio and run `SmartMall.Kiosk`.

The kiosk requires the API to be running and reachable using the API
base URL configured by the application.

### 4. Run the Mobile Application

``` bash
cd smartmall-mobile
npm install
npm run dev
```

Configure the mobile application's API base URL to point to the machine
running the .NET API. When testing on a physical device, use the
development machine's reachable LAN IP address rather than `localhost`.

### 5. Run the AI Service

``` bash
cd GCC-SmartMall-RAG
python -m venv .venv
```

Activate the virtual environment.

**Windows PowerShell:**

``` powershell
.venv\Scripts\Activate.ps1
```

Install dependencies:

``` bash
pip install -r requirements.txt
```

Start the FastAPI service using the module configured in the repository.
For example, if the application entry point is `app.main:app`:

``` bash
uvicorn app.main:app --reload --host 0.0.0.0 --port 8000
```

Check the repository's actual entry-point module if it differs.

------------------------------------------------------------------------

## Configuration

Do not commit secrets or production credentials to Git.

Use environment variables or local, ignored configuration files for
values such as:

``` env
OPENAI_API_KEY=your_openai_api_key
PINECONE_API_KEY=your_pinecone_api_key
PINECONE_INDEX_NAME=gcc-smartmall-knowledge

DATABASE_URL=your_database_connection_string
```

The exact variable names must match the settings implementation in
`GCC-SmartMall-RAG`.

For the .NET API, configure the database connection string and other
environment-specific settings using the project's configuration system
or user secrets.

For frontend applications, configure the API base URL using the
environment-variable convention used by that frontend.

------------------------------------------------------------------------

## API Overview

The following endpoints are examples of implemented or planned API
capabilities. Confirm the current controllers and route definitions
before relying on an endpoint.

  -------------------------------------------------------------------------------------
  Endpoint                                          Purpose
  ------------------------------------------------- -----------------------------------
  `GET /api/Search?q={query}`                       Search mall content

  `GET /api/Search/suggestions?q={query}`           Retrieve search suggestions

  `GET /api/Map/route?startId={id}&destNode={id}`   Retrieve an indoor route

  `GET /health`                                     Check the AI service health

  `POST /api/ask`                                   Submit a question to the AI
                                                    assistant
  -------------------------------------------------------------------------------------

The AI service and .NET API may expose separate health endpoints.

------------------------------------------------------------------------

## Indoor Map and Navigation

The indoor navigation workflow uses a graph of map nodes and
connections. Each node represents a location or routing point, while
edges represent walkable connections.

A planned map-asset workflow is:

1.  Obtain or prepare the GCC floor-map source.
2.  Convert or trace the floor plan into SVG using a vector graphics
    editor such as Inkscape.
3.  Prepare the geometry and layout for 3D modeling in Blender.
4.  Export the 3D model to a web-compatible format such as GLB.
5.  Display the map in the kiosk using the selected rendering approach.
6.  Connect map destinations to the backend route-node IDs.

The map's visual coordinates and the route graph must stay aligned. A 3D
model by itself does not calculate routes; route connectivity and
destination-node mapping are also required.

------------------------------------------------------------------------

## AI SmartMall Assistant

The AI backend is maintained in the `GCC-SmartMall-RAG` project.

### Structured Database Tools

The assistant can use tools to retrieve structured information,
including:

-   Shops and stores
-   Food and dining
-   Facilities
-   Promotions
-   Entertainment
-   Parking information

The exact results depend on the database records and the tools currently
enabled in the orchestrator.

### Document Retrieval

The document knowledge base is organized into namespaces such as:

-   `policies`
-   `guides`
-   `mall-info`
-   `security`

The retrieval workflow combines semantic vector search and keyword-based
retrieval, then uses Reciprocal Rank Fusion (RRF) to combine ranked
results. Retrieved passages are used as context when generating an
answer.

### AI Service Endpoints

``` http
GET /health
POST /api/ask
```

Example request shape (confirm the current Pydantic request model before
use):

``` json
{
  "question": "Where can I find an ATM?"
}
```

------------------------------------------------------------------------

## Development Workflow

1.  Create a feature branch before implementing a new feature.
2.  Keep API, kiosk, mobile, and AI-service responsibilities separated.
3.  Test API endpoints independently before integrating them with the
    UI.
4.  Validate database retrieval results against actual mall records.
5.  Test AI answers against known questions and expected source
    information.
6.  Test navigation routes using known start and destination nodes.
7.  Keep secrets in local configuration and out of source control.
8.  Update this README when setup steps, endpoints, or architecture
    change.

------------------------------------------------------------------------

## Future Enhancements

Potential future improvements include:

-   Complete 3D interactive indoor map experience.
-   Improved destination guidance and route visualization.
-   QR-based navigation handoff between kiosk and mobile.
-   More complete Find My Car experience.
-   Expanded mall knowledge base and document coverage.
-   Better retrieval evaluation and answer-grounding tests.
-   Multilingual visitor interaction.
-   More comprehensive promotions and event updates.
-   Improved accessibility and kiosk usability.

------------------------------------------------------------------------

## Contributing

Contributions should follow the repository's existing code structure and
conventions. Include a clear description of the change and test the
affected component before submitting a pull request.

## License

Add the project's selected license and ownership information here before
public distribution.


## testing in swagger
https://localhost:7006/swagger
http://localhost:5120/swagger
