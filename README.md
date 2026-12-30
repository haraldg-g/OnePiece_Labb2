# One Piece Card Collection Manager

## Project Overview

One Piece Card Collection Manager is a WPF desktop application developed in C# as part of a .NET development course.

The application allows users to manage their One Piece TCG card collections, import and manage decklists, and compare saved decks against their owned cards.

Card information is retrieved from an external data source, Koala Kollect, and stored locally in a database using Entity Framework Core.

## Features

### Card Library

-   Browse the available card database.
    
-   Search for cards.
    
-   Filter cards by color, expansion and category.
    
-   View cards in English and Japanese.
    
-   Update the local card database through manual import.
    
-   Add cards to a collection directly from the card library.
    

### Collection Management

-   Create and manage multiple collections.
    
-   Manage owned quantities.
    
-   Remove cards from collections.
    

### Deck Builder

-   Import existing decklists.
    
-   Create and save custom decklists.
    
-   Edit existing decklists.
    
-   Delete saved decklists.
    
-   Export decklists.
    

### Deck Comparison

-   Compare saved decklists against a selected collection.
    
-   See how many cards are owned and missing.
    
-   View missing cards and their required quantities.
    
-   Compare multiple decks to identify which requires the fewest additional cards.
    

## Technologies

-   C#
    
-   .NET
    
-   WPF
    
-   XAML
    
-   Entity Framework Core
    
-   SQL Server
    
-   MVVM architecture
    
-   Git and GitHub
    

## Card Data Import

Card information is retrieved from [Koala Kollect](https://github.com/hotavocado/koala-kollect-data), an external One Piece Card Game database.

The application stores the imported information locally and supports:

-   Importing new cards.
    
-   Updating existing card information.
    
-   Importing card versions and language-specific observations.
    
-   Maintaining relationships between cards, expansions and colors.
    

The database is initially populated automatically when the application is launched for the first time. Users can also manually import the latest available data through the Card Library.

The local database schema is updated automatically through Entity Framework Core migrations.


### Data Attribution

The card dataset is provided by [Koala Kollect](https://github.com/hotavocado/koala-kollect-data) and is licensed under the Creative Commons Attribution 4.0 International (CC BY 4.0) license.

Credit goes to Koala Kollect for providing the card database and related data.

The CC BY 4.0 license applies to the dataset and does not grant rights to the underlying One Piece Card Game card text or images.

One Piece Card Game, including its card artwork and text, is owned by its respective rights holders, including Bandai, Eiichiro Oda, Shueisha and Toei Animation. This application is an independent project and is not affiliated with or endorsed by Bandai.

## Image Caching

Card images are downloaded when they are first needed and stored locally.

When an image is requested again, the locally cached version is used instead of downloading it again. This reduces unnecessary network requests and improves loading times.

If an image cannot be retrieved, the application displays a placeholder image instead.


## Installation and Setup

The application handles the initial database setup automatically.

On startup, it:

-   Applies any pending Entity Framework Core migrations.
    
-   Creates the database if it does not already exist.
    
-   Seeds the required languages and colors.
    
-   Imports the initial card data if the database is empty.
    

No manual database creation or initial card import is required, provided the database connection is configured correctly and the Windows user has sufficient permissions.

### First Startup

The first application startup may take longer than usual because the database is initialized and the initial card data, card versions and observations are imported from Koala Kollect.

Once the initial import is complete, subsequent startups should be significantly faster.


### Database Configuration

The application uses SQL Server and .NET User Secrets to manage local database configuration.

Sensitive configuration is stored outside the project directory and is not included in the Git repository.

Before running the application, configure User Secrets for the WPF project:

1.  Open the solution in Visual Studio.
    
2.  Right-click the WPF project and select **Manage User Secrets**.
    
3.  Add the following configuration to `secrets.json`:
    

```
{
  "Database": {
    "Server": "localhost",
    "Name": "OnePieceLabb2DB",
    "IntegratedSecurity": true
  }
}
```

4.  Make sure SQL Server is installed and running on your machine.
    
5.  Start the application.
    

The example above uses Windows Authentication. Update the server value if you use a named SQL Server instance.

Each user must configure their own local database settings. The `secrets.json` file is not included when cloning the repository.

## Usage

### 1. Card Library

The Card Library is the starting point of the application. It displays the available One Piece TCG cards and allows users to search and filter cards by color, expansion, category and language.

<p align="center">
  <img src="docs/images/card-library.png" width="700">
</p>

The card database can also be updated manually using the **Update Card Database** button.

Clicking a card opens its information view, where the user can select a collection and add the card with the desired quantity.

<p align="center">
  <img src="docs/images/card-information.png" width="500">
</p>

### 2. Collection Management

Users can create and manage multiple collections. When opening the Collection view, the selected collection and its cards are displayed together with their owned quantities.

<p align="center">
  <img src="docs/images/collection.png" width="700">
</p>

If no collection exists, the application opens the Create Collection view instead.

<p align="center">
  <img src="docs/images/create-collection.png" width="500">
</p>

### 3. Deck Builder

The Deck Builder allows users to create, import, edit, export and delete decklists.

<p align="center">
  <img src="docs/images/deck-overview.png" width="600">
</p>

Users can either create a new deck or select one of their previously saved decks.

When importing a decklist, the user provides a deck name and pastes the decklist in the required format. The leader must be listed on the first line, followed by the remaining cards.

<p align="center">
  <img src="docs/images/create-deck.png" width="500">
</p>

Selecting an existing deck opens its overview, displaying the leader, deck statistics and the complete decklist. From this view, users can also edit, export or delete the deck.

<p align="center">
  <img src="docs/images/decklist-overview.png" width="500">
</p>

### 4. Example Decklists

The following example decklists are included in the repository and can be used to test the deck import and comparison features.

- [Enel Deck](docs/examples/enel-deck.txt)
- [Gecko Moria Deck](docs/examples/geckomoria-deck.txt)
- [Monkey D. Luffy Deck](docs/examples/luffy-deck.txt)
- [Rocks D. Xebec Deck](docs/examples/rocks-deck.txt)

Download a decklist and import it through the Deck Builder.

These examples can also be used to compare different decklists against your card collection.

Note: To use the deck comparison feature, cards from the decklist must first be added to one of your collections.

### 5. Deck Comparison

The Deck Comparison feature allows users to compare their saved decklists against a selected collection.

<p align="center">
  <img src="docs/images/deck-comparison.png" width="600">
</p>

The overview displays the completion progress of each deck, the number of missing cards and identifies which deck requires the fewest additional cards.

Selecting **View details** opens a more detailed breakdown of the missing cards, including their required quantities and how many copies are already owned.

<p align="center">
  <img src="docs/images/deck-missing.png" width="500">
</p>

## Known Limitations

### Performance

Filtering and searching can take some time because of the amount of card data being handled. Applying multiple filters in quick succession can occasionally cause issues.

### External Card Data

The available card database depends on updates made by Koala Kollect. If new expansions or cards have not yet been added to the external source, they will not be available in the application until the source is updated and the user imports the latest data.

At the time of writing, the external data source does not yet include EB05 and OP18. Decklists containing unsupported cards may not be imported correctly, as the application cannot match cards that are not present in the local database.
