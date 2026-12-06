using LineCat.Core.Entity;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Options;

namespace LineCat.Core.Options;

internal class LineCatOptionsSetup : IConfigureOptions<LineCatOptions>
{
    private readonly IConfiguration _configuration;

    /// <summary>
    /// 初始化一个<see cref="OsharpOptionsSetup"/>类型的新实例
    /// </summary>
    public LineCatOptionsSetup(IConfiguration configuration)
    {
        _configuration = configuration;
    }

    /// <summary>Invoked to configure a TOptions instance.</summary>
    /// <param name="options">The options instance to configure.</param>
    public void Configure(LineCatOptions options)
    {
        SetDbContextOptions(options);

        IConfigurationSection section;
        //OAuth2
        //section = _configuration.GetSection("LineCat:OAuth2");
        //IDictionary<string, OAuth2Options> dict = section.Get<Dictionary<string, OAuth2Options>>();
        //if (dict != null)
        //{
        //    foreach (KeyValuePair<string, OAuth2Options> item in dict)
        //    {
        //        options.OAuth2S.Add(item.Key, item.Value);
        //    }
        //}

        //MailSender
        section = _configuration.GetSection("LineCat:MailSenderOptions");
        MailSenderOptions sender = section.Get<MailSenderOptions>();
        if (sender != null)
        {
            if (sender.SenderPassword == null)
            {
                sender.SenderPassword = _configuration["LineCat:MailSenderOptions:SenderPassword"];
            }
            options.MailSender = sender;
        }

        //JwtOptions
        section = _configuration.GetSection("LineCat:Jwt");
        JwtOptions jwt = section.Get<JwtOptions>();
        if (jwt != null)
        {
            if (jwt.Secret == null)
            {
                jwt.Secret = _configuration["LineCat:Jwt:Secret"];
            }
            options.Jwt = jwt;
        }

        //CookieOptions
        //section = _configuration.GetSection("LineCat:Cookie");
        //CookieOptions cookie = section.Get<CookieOptions>();
        //if (cookie != null)
        //{
        //    options.Cookie = cookie;
        //}

        //MvcOptions
        //section = _configuration.GetSection("LineCat:Mvc");
        //MvcOptions mvc = section.Get<MvcOptions>();
        //if (mvc != null)
        //{
        //    options.Mvc = mvc;
        //}

        //CorsOptions
        //section = _configuration.GetSection("LineCat:Cors");
        //CorsOptions cors = section.Get<CorsOptions>();
        //if (cors != null)
        //{
        //    options.Cors = cors;
        //}

        // RedisOptions
        //section = _configuration.GetSection("LineCat:Redis");
        //RedisOptions redis = section.Get<RedisOptions>();
        //if (redis != null)
        //{
        //    if (redis.Configuration.IsMissing())
        //    {
        //        throw new OsharpException("配置文件中Redis节点的Configuration不能为空");
        //    }
        //    options.Redis = redis;
        //}

        // SwaggerOptions
        //section = _configuration.GetSection("LineCat:Swagger");
        //SwaggerOptions swagger = section.Get<SwaggerOptions>();
        //if (swagger != null)
        //{
        //    if (swagger.Endpoints.IsNullOrEmpty())
        //    {
        //        throw new OsharpException("配置文件中Swagger节点的EndPoints不能为空");
        //    }

        //    if (swagger.RoutePrefix == null)
        //    {
        //        swagger.RoutePrefix = "swagger";
        //    }
        //    options.Swagger = swagger;
        //}

        // HttpEncrypt
        //section = _configuration.GetSection("LineCat:HttpEncrypt");
        //HttpEncryptOptions httpEncrypt = section.Get<HttpEncryptOptions>();
        //if (httpEncrypt != null)
        //{
        //    options.HttpEncrypt = httpEncrypt;
        //}
    }

    /// <summary>
    /// 初始化上下文配置信息，首先以LineCat配置节点中的为准，
    /// 不存在LineCat节点，才使用ConnectionStrings的数据连接串来构造SqlServer的配置，
    /// 保证同一上下文类型只有一个配置节点
    /// </summary>
    /// <param name="options"></param>
    private void SetDbContextOptions(LineCatOptions options)
    {
        IConfigurationSection section = _configuration.GetSection("LineCat:DbContexts");
        IDictionary<string, LineCatDbContextOptions>? dict = section.Get<Dictionary<string, LineCatDbContextOptions>>();
        if (dict == null || dict.Count == 0)
        {
            string? connectionString = _configuration["ConnectionStrings:DefaultDbContext"];
            if (connectionString == null)
            {
                return;
            }
            LineCatDbContextOptions dbContextOptions = new LineCatDbContextOptions()
            {
                DbContextTypeName = "LineCat.EFCore.DefaultDbContext,LineCat.EFCore",
                ConnectionString = connectionString,
                DatabaseType = DatabaseType.SqlServer,
                //Slaves = Array.Empty<SlaveDatabaseOptions>()
            };
            options.DbContexts.Add("DefaultDbContext", dbContextOptions);
            return;
        }
        var repeated = dict.Values.GroupBy(m => m.DbContextType).FirstOrDefault(m => m.Count() > 1);
        if (repeated != null)
        {
            throw new Exception($"数据上下文配置中存在多个配置节点指向同一个上下文类型：{repeated.First().DbContextTypeName}");
        }

        foreach (KeyValuePair<string, LineCatDbContextOptions> pair in dict)
        {
            options.DbContexts.Add(pair.Key, pair.Value);
        }
    }
}
