namespace StorefrontSystem.API.Middlewares
{
    public class CorsMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly IConfiguration _config;

        public CorsMiddleware(RequestDelegate next, IConfiguration config)
        {
            _next = next;
            _config = config;
        }

        public async Task Invoke(HttpContext context)
        {
            var origins = _config
                .GetSection("Cors:AllowedOrigins")
                .Get<string[]>();

            var requestOrigin = context.Request.Headers["Origin"].ToString();

            if (!string.IsNullOrEmpty(requestOrigin) &&
                origins != null &&
                origins.Contains(requestOrigin))
            {
                context.Response.Headers["Access-Control-Allow-Origin"] = requestOrigin;
            }

            context.Response.Headers["Access-Control-Allow-Methods"] = "*";
            context.Response.Headers["Access-Control-Allow-Headers"] = "*";

            if (context.Request.Method == "OPTIONS")
            {
                context.Response.StatusCode = 200;
                return;
            }

            await _next(context);
        }
    }
}
