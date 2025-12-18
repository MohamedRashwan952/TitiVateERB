using MailKit.Net.Smtp;
using MailKit.Security;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Composition;
using System.Linq;
using System.Threading.Tasks;
using TitiVat.Entities;
using TitiVat.Models;
using TitiVat.Models.inventory;

using static TitiVat.Models.WRep;
using System.Security.Claims; // للتعامل مع ClaimTypes
using Microsoft.Extensions.DependencyInjection;

namespace TitiVat.Data
{
    public class TitiVateContext : DbContext
    {

        // استخدم حقن التبعيات في المنشئ
        public TitiVateContext(DbContextOptions<TitiVateContext> options
                            )
            : base(options)
        {
        }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<ErrorProject>(entity =>
            {
                entity.HasNoKey();
                entity.ToTable((string?)null); // كلاس للقراءة فقط
                entity.Property(e => e.ProjectID);
                entity.Property(e => e.ProjectName);
                entity.Property(e => e.Issue);
            });
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<WRep>()
                       .HasOne(r => r.Category)
                       .WithMany(c => c.wRep)
                       .HasForeignKey(r => r.CategoryID);

            modelBuilder.Entity<WSysEmail>(entity =>
            {
                entity.HasIndex(e => new { e.SettingType, e.SettingKey })
                    .IsUnique();
            });

            modelBuilder.Entity<WEmailLog>(entity =>
            {
                entity.Property(e => e.Status)
                    .HasDefaultValue("Pending");

                entity.HasIndex(e => e.Status);
                entity.HasIndex(e => e.SendDate);
            });

            modelBuilder.Entity<WEmailTemp>(entity =>
            {
                entity.HasIndex(e => e.TemplateName)
                    .IsUnique();
            });

            modelBuilder.Entity<WEmailAttachment>(entity =>
            {
                entity.HasOne(d => d.EmailLog)  // Changed from EmailLog to WEmailLog
                     .WithMany(p => p.Attachments)
                     .HasForeignKey(d => d.EmailLogID)
                     .OnDelete(DeleteBehavior.Cascade);
            });
        }
        //Email
        public DbSet<WEmailLog> WEmailLog { get; set; } 
        public DbSet<WEmailTemp> WEmailTemp { get; set; } 
        public DbSet<WSysEmail> WSysEmail { get; set; } 
        public DbSet<WEmailAttachment> WEmailAttachment { get; set; }
        //Log
        public DbSet<WLogChange> WLogChange { get; set; }
        public DbSet<WLoginLog> WLoginLog { get; set; }
        //NavBar
        public DbSet<WXCon> WXCon { get; set; }
        public DbSet<WXGroup> WXGroup { get; set; }
        //Setup
        public DbSet<WXSet> WXSet { get; set; }
        public DbSet<WXSetGr> WXSetGr { get; set; }

        // Profile Table
        public DbSet<Profile> Profile { get; set; }
        public DbSet<ZBranch> ZBranch { get; set; }
        public DbSet<ZDepartment> ZDepartment { get; set; }
        public DbSet<ZDivision> ZDivision { get; set; }
        public DbSet<ZEmpCompany> ZEmpCompany { get; set; }
        public DbSet<ZEmpStatus> ZEmpStatus { get; set; }
        public DbSet<ZGender> ZGender { get; set; }
        public DbSet<ZJobCategory> ZJobCategory { get; set; }
        public DbSet<ZJobTitle> ZJobTitle { get; set; }
        public DbSet<ZJobType> ZJobType { get; set; }
        public DbSet<ZMaritalStatus> ZMaritalStatus { get; set; }
        public DbSet<ZNationality> ZNationality { get; set; }
        public DbSet<ZPosition> ZPosition { get; set; }
        public DbSet<ZReligion> ZReligion { get; set; }
        public DbSet<ZSection> ZSection { get; set; }
        public DbSet<ZSocialStatus> ZSocialStatus { get; set; }
        public DbSet<ZWorkPlace> ZWorkPlace { get; set; }

        // Customers Table
        public DbSet<Customers> Customers { get; set; }
        public DbSet<CustomerAttachment> CustomerAttachments { get; set; }
        public DbSet<ZCountry> ZCountry { get; set; }
        public DbSet<ZCity> ZCity { get; set; }
        public DbSet<ZAccountType> ZAccountType { get; set; }
        public DbSet<ZAccountStatus> ZAccountStatus { get; set; }
        public DbSet<ZInstallmentsStatus> ZInstallmentsStatus { get; set; }
        public DbSet<ZTicketsStatus> ZTicketsStatus { get; set; }
        public DbSet<ZRiskLevel> ZRiskLevel { get; set; }
        public DbSet<ZSegment> ZSegment { get; set; }
        public DbSet<ZPaymentMethod> ZPaymentMethod { get; set; }
        public DbSet<ZSource> ZSource { get; set; }
        public DbSet<ZCustomerStatus> ZCustomerStatus { get; set; }
        public DbSet<ZPriority> ZPriority { get; set; }
        public DbSet<ZCustomerType> ZCustomerType { get; set; }
        public DbSet<ZLivesIn> ZLivesIn { get; set; }
        public DbSet<ZLanguage> ZLanguage { get; set; }
        public DbSet<ZCustomerTitle> ZCustomerTitle { get; set; }
        public DbSet<ZCurrency> ZCurrency { get; set; }
        public DbSet<ZPayment> ZPayment { get; set; }
        public DbSet<ZInstallment> ZInstallment { get; set; }
        public DbSet<ZAccount> ZAccount { get; set; }
        public DbSet<SupportTicketHistory> SupportTicketHistory { get; set; }
        public DbSet<SupportTicket> SupportTicket { get; set; }



        public DbSet<Activityes> ZActivity { get; set; } 
        public DbSet<JobSales> ZJobSales { get; set; } 
        public DbSet<ReportingManager> ZReportingManager { get; set; } 
        public DbSet<OrientationStatuses> ZOrientationStatuses { get; set; } 
        public DbSet<CaseLabel> ZCaseLabel { get; set; } 
        public DbSet<Stauts> ZStauts { get; set; } 
        public DbSet<DeveloperCompany> ZDeveloperCompany { get; set; } 
        public DbSet<Floor> ZFloor { get; set; } 
        public DbSet<Location> ZLocation { get; set; } 
        public DbSet<StatusInventory> ZStatusInventory { get; set; } 
        public DbSet<Phases> ZPhases { get; set; } 


       
        public DbSet<WSysUs> WSysUs { get; set; } 
        public DbSet<WSysSettings> wSysSettings { get; set; } 
       
      
        public DbSet<WebViwe> WebViwe { get; set; }
        public DbSet<WRepCat> WRepCat => Set<WRepCat>();
        public DbSet<WRep> WRep => Set<WRep>();
        public DbSet<WUG> WUG { get; set; }
        public DbSet<WUGM> WUGM { get; set; }
        public DbSet<WPer> WPer { get; set; }
        public DbSet<WGPer> WGPer { get; set; }


        public DbSet<Projects> ZProjects { get; set; } 
        public DbSet<Company> ZCompany { get; set; } 
        public DbSet<Sales> Sales { get; set; } 
        public DbSet<BrokersData> BrokersData { get; set; } 
        public DbSet<Inventorys> Inventory { get; set; }
        public DbSet<Commission> Commissions { get; set; }
        public DbSet<ErrorProject> ErrorProjects { get; set; }



    }
}
