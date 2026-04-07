# spacehive-take-home-test
## Storefront system
> Tech stack : .Net Core, Angular, SQLite, Redis, Docker

### Introduction
* Applied the repository, unit of work and specification pattern in **.NET Core** to decouple the data layer from the business logic layer.
* Built basket and caching with **Redis** and **Docker**. Used **ASP.NET** Identity and **JWT** for user authentication and Role based authorization.
* Developed pagination, sorting, searching, and filtering features in frontend using **TypeScript**, **Angular**, and **Bootstrap**
* Utilized **Stripe** Webhooks to handle payments.

### Test Data
* Test account:
  * email: admin@test.com
  * password: Admin123!
* Demo test credit card:
  * card number: 4242 4242 4242 4242
  * card expiry: any future date
  * card cvc: any three digits

----

### Local build
<b>Step 1. Clone the GitHub project to the local directory</b>

`git clone https://github.com/bhakti-chaniyara/spacehive-take-home-test.git`

<b>Step2. Create a Stripe developer account</b>
1. Go to offical Stripe website to register for a developer account to use the payment feature: [https://dashboard.stripe.com/register](https://dashboard.stripe.com/register)

<b>Step 3. Start backend</b>
1. Go to the `StorefrontSystem` folder. Open `StorefrontSystem.slnx`.
2. Fill in your Stripe `PublishableKey` and `SecretKey` in the `appsettings.json` file.
3. Use [Stripe CLI](https://docs.stripe.com/stripe-cli#login-account) to test Webhooks functions.
   * (1) Run `stripe login` in the terminal.
   * (2) Run `stripe listen -f https://localhost:44309/api/payments/webhooks` to create a local listener. You will get a webhook signing key returned by this command. Pass the webhook signing key to the `WhSecret` in the `appsettings.json` file.

4. Run `dotnet watch` in the terminal.
5. If the backend runs successfully, the terminal should show messages like this:
```shell
info: Microsoft.Hosting.Lifetime[14]
      Now listening on: https://localhost:44309
info: Microsoft.Hosting.Lifetime[0]
      Application started. Press Ctrl+C to shut down.
info: Microsoft.Hosting.Lifetime[0]
      Hosting environment: Development
info: Microsoft.Hosting.Lifetime[0]
      Content root path: .../skinet/API
```
6. Use a list of test card provided by Stripe to test the payment function: [https://docs.stripe.com/testing#cards](https://docs.stripe.com/testing#cards)
7. (Optional) open [https://localhost:44309/swagger/index.html](https://localhost:44309/swagger/index.html) to see Swagger API.

<b>Step 4. Start Docker to use Redis in-memory storage for the basket</b>
1. Run `docker-compose up` in the terminal.
<!---
3. Open [http://localhost:8081/](http://localhost:8081/) to access the Redis:
   - username: `root`
   - password: `secret`
--->

<b>Step 5. Start frontend</b>
1. Go to the `StorefrontSystem.UI` folder.
2. Run `npm install` to install dependencies if it's your first time running the project.
3. Run `npm start` in the terminal.
4. Open [http://localhost:4200](http://localhost:4200/)

----

