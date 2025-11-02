using ERP_Model.Models;
using ERP_Services.Services.Implementation;
using ERP_Services.Services.Interface;
using ERP_System.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using NuGet.Protocol;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllersWithViews();

builder.Services.AddControllersWithViews().AddRazorRuntimeCompilation();

builder.Services.AddDbContext<ErpsystemDbContext>(options =>
{
    options.UseSqlServer(builder.Configuration.GetConnectionString("Mycon"));
});

builder.Services.AddDbContext<ApplicationContext>(options =>
{
    options.UseSqlServer(builder.Configuration.GetConnectionString("Mycon"));
});

builder.Services.AddControllersWithViews()
    .AddJsonOptions(options =>
    {
        options.JsonSerializerOptions.ReferenceHandler = System.Text.Json.Serialization.ReferenceHandler.IgnoreCycles;
        options.JsonSerializerOptions.WriteIndented = true;
    });

builder.Services.AddIdentity<IdentityUser, IdentityRole>().AddEntityFrameworkStores<ApplicationContext>();


builder.Services.AddTransient<IQualificationService, QualificationService>();
builder.Services.AddTransient<ISpecializationService, SpecializationService>();
builder.Services.AddTransient<IStateService, StateService>();
builder.Services.AddTransient<ICityService, CityService>();
builder.Services.AddTransient<ILocationService, LocationService>();
builder.Services.AddTransient<ILeadSourceService, LeadSourceService>();
builder.Services.AddTransient<ITechnologyService, TechnologyService>();
builder.Services.AddTransient<IFeeModeService, FeeModeService>();
builder.Services.AddTransient<IDesignationService, DesignationService>();
builder.Services.AddTransient<IExamLevelService, ExamLevelService>();
builder.Services.AddTransient<IGenderService, GenderService>();
builder.Services.AddTransient<ITrainingCourseService, TrainingCourseService>();
builder.Services.AddTransient<ITrainningTopics, TrainingTopicService>();
builder.Services.AddTransient<ITopicContentService, TopicContentService>();
builder.Services.AddTransient<ITrainingCourseFeeService, TrainingCourseFeeService>();
builder.Services.AddTransient<ITrainingCourseTopicService, TrainingCourseTopicService>();
builder.Services.AddTransient<IStudentService, StudentService>();
builder.Services.AddTransient<ICenterService, CenterService>();
builder.Services.AddTransient<IEmployeeService, EmployeeService>();
builder.Services.AddScoped<IRazorViewToStringRenderer, RazorViewToStringRenderer>();




var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();
app.UseAuthentication();
app.UseAuthorization();


app.MapAreaControllerRoute(
    areaName: "MasterArea",
    name: "MasterArea",
    pattern: "MasterArea/{controller}/{action}/{id?}"

    );

app.MapAreaControllerRoute(
    areaName: "Developer",
    name: "Developer",
    pattern: "Developer/{controller}/{action}/{id?}"

    );

app.MapAreaControllerRoute(
    areaName: "StudentArea",
    name: "StudentArea",
    pattern: "StudentArea/{controller}/{action}/{id?}"

    );

app.MapAreaControllerRoute(
    areaName: "EmployeeArea",
    name: "EmployeeArea",
    pattern: "EmployeeArea/{controller}/{action}/{id?}"

    );

app.MapAreaControllerRoute(
    areaName: "Accountant",
    name: "Accountant",
    pattern: "Accountant/{controller}/{action}/{id?}"

    );


app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

//app.MapControllerRoute(
//    name: "default",
//    pattern: "{controller=Home}/{action=Index}/{id?}");


//app.MapAreaControllerRoute(
//    name: "MasterArea",
//    areaName: "MasterArea",
//    pattern: "{area:Exists}/{controller=Qualification}/{action=Index}/{id?}"
//    );  


//app.MapAreaControllerRoute( 
//    name: "Developer",
//    areaName: "Developer",
//    pattern: "{area:Exists}/{controller=TrainingCourse}/{action=Index}/{id?}"
//    );

//app.MapAreaControllerRoute(
//    name: "StudentArea",
//    areaName: "StudentArea",
//    pattern: "{area:Exists}/{controller=StudentAccount}/{action=Registration}/{id?}"
//    );

//app.MapAreaControllerRoute(
//    name: "EmployeeArea",
//    areaName: "EmployeeArea",
//    pattern: "{area:Exists}/{controller=Employee}/{action=Registration}/{id?}"
//    );

app.Run();
    