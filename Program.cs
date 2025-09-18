using Microsoft.EntityFrameworkCore;
using SchoolApi.Data;
using SchoolApi.Repo;
using SchoolApi.Service;
using SchoolManagementSystem.Repo;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllersWithViews();

builder.Services.AddDbContext<ApplicationDbContext>
(
     options => options.UseSqlServer
     (
         builder.Configuration.GetConnectionString("dbconn")
     )
 );

builder.Services.AddControllers();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

//Add Scoped
builder.Services.AddScoped<UserRepo, UserService>();
builder.Services.AddScoped<ParentRepo, ParentService>();
builder.Services.AddScoped<NoticeRepo, NoticeService>();
builder.Services.AddScoped<AuthRepo, AuthService>();
builder.Services.AddScoped<StaffRepo, StaffService>();
builder.Services.AddScoped<ClassRepo, ClassService>();
builder.Services.AddScoped<TransportRepo, TransportService>();
builder.Services.AddScoped<SubjectRepo, SubjectService>();
builder.Services.AddScoped<StudentRepo, StudentService>();
builder.Services.AddScoped<ExamRepo, ExamService>();
builder.Services.AddScoped<ResultRepo, ResultService>();
builder.Services.AddScoped<ParentRepo, ParentService>();
builder.Services.AddScoped<TeacherRepo, TeacherService>();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();