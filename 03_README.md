## Now we move to real CRUD step: POST (Create User).
This is the most important concept in APIs because it teaches us:
How frontend sends data, How JSON enters backend, How objects are created in C#, How “Create” works in CRUD
## Add a new endpoint inside your Controllers/UserController.cs
## Add POST Method

Add following code below your GET method:

[HttpPost]
public IActionResult CreateUser(User user)
{
    users.Add(user);
    return Ok(users);
}

Here browser (client) sends (post) data to Server, Server automatically calls CreateUser(User user) and takes JSON from request body and convert it into a User object, now user has data coming from browser (client). after this it appends data to users list by executing users.Add(user); After this it again return OK status with all user data in users list from server to browser (client)

## Example JSON you will send:

{
  "id": 3,
  "name": "Ahmed",
  "email": "ahmed@test.com"
}

ASP.NET automatically converts it into:

User user = new User
{
    Id = 3,
    Name = "Ahmed",
    Email = "ahmed@test.com"
};

This process is called: Model Binding

## GET 
Browser
   |
GET /api/user
   |
Server
   |
JSON response
   |
Browser

## POST
Browser
   |
POST /api/user
+
JSON BODY
{
 "id": 3,
 "name": "Ahmed"
}
   |
Server
   |
Creates User
   |
Response
   |
Browser

## Browser address bars can only send GET requests to server
## CANNOT directly type POST in browser URL bar.
Use following methods for POST  
## (1) HTML 
<form method="post"> 

## (2) Java Script 
fetch('/api/user', {
    method: 'POST',
    body: JSON.stringify({
        "id": 3,
        "name": "Ahmed",
        "email": "ahmed@test.com"
    }),
    headers: {
        'Content-Type': 'application/json'
    }
})

## (3) Swagger

## SUPER IMPORTANT INDUSTRY RULE
## Method	    Purpose
GET	            Read data
POST	        Create data
PUT	            Update data
DELETE	        Remove data

## This is called: REST API Convention