# Forum App
ASP.NET Core Forum App 

## Overview 
An ASP.NET Core web app intended to work like Reddit maybe - a number of discussions over various topics placed in categories and subcategories. 

Users can 
- browse and view discussions 
- register and log in 
    - participate in discussions with comments 
        - edit and delete their own comments 
    - open discussions 
        - edit their discussions titles and descriptions 
    - give up or down-votes to other users' comments 
    - find on their dashboard a list of the discussions they participated in 

## Database 
Entity Framework Core + MS SQL Server 
### Connection String 

*.appsettings.json* 

    "Server=.; Database=ForumAppDB; User Id=*****; Password=*******; TrustServerCertificate=True;" 

### Database Entities 

#### Application User 
- Id 
- FirstName 
- LastName 
- Birthdate 
- Country 

#### Discussion 
- Id 
- Title 
- Description 
- CategoryId 
- OpenerUserId 

#### Comment 
- Id 
- Text 
- CreatedAt 
- UpdatedAt 
- DiscussionId 
- UserId 

#### Category 
- Id 
- Name 
- Description  

#### Vote 
- UserId 
- CommentId 
- VoteType 

## Seed  
The seed contains a few categories, discussions with comments and users, as well as a few countries to choose from when user registers. 

### Users 
There are three users seeded. All share the same password. 

| Name | Username | Password |
| -------------- | -------------- | -------------- |
| Marina Marinova | marina@softuni.bg | parola | 
| Ivan Ivanov | ivan@softuni.bg | parola | 
| Stancho Stanchev | stancho@softuni.bg | parola | 

