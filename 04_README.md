## Now PUT = Update User.
POST -> Create new user (as did previously)
PUT -> Update existing user
## EXAMPLE
Current user: JSON
{
  "id": 1,
  "name": "Ali",
  "email": "ali@test.com"
}
We want to change: Ali -> Ali Khan
## So browser (client) send this JSON with PUT method to server (backend):
{
  "id": 1,
  "name": "Ali Khan",
  "email": "ali@test.com"
}

## Server finds user Id = 1 and updates it.

## Add PUT in Controllers/UserController.cs
Add following code below your POST method

[HttpPut("{id}")]
public IActionResult UpdateUser(int id, User updatedUser)
{
    var existingUser = users.FirstOrDefault(u => u.Id == id);

    if (existingUser == null)
    {
        return NotFound("User not found");
    }

    existingUser.Name = updatedUser.Name;
    existingUser.Email = updatedUser.Email;

    return Ok(existingUser);
}

## Route Parameter
[HttpPut("{id}")]

## This means: Accept ID from URL
Example: /api/user/1 
Here: 1 goes into: int id parameter in UpdateUser function which is called automatically by server upon PUT request from client.

## Method Parameters
(int id, User updatedUser)

## Two things come into API:
(1) URL parameter
/api/user/1
becomes: id = 1

(2) Request Body JSON
{
  "name": "Ali Khan",
  "email": "ali@test.com"
}

This JSON becomes updatedUser object.

## users.FirstOrDefault(u => u.Id == id);
Find first user whose ID matches.
If: id = 1 it searches: User.Id == 1

## NULL checking & return 404 not found status

## update data
existingUser.Name = updatedUser.Name;
existingUser.Email = updatedUser.Email;

## return updated data with 200 OK status
return Ok(existingUser); 


## Real Enterprise Insight
This URL: /api/user/1
means: Operate on specific resource with ID = 1

## This REST convention is used everywhere:
PUT    /api/products/100
DELETE /api/orders/55
GET    /api/customer/7

## DELETE same as above