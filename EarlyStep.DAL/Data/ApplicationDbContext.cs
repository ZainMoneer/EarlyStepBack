using EarlyStep.DAL.Model;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace EarlyStep.DAL.Data;

public class ApplicationDbContext : IdentityDbContext<ApplicationUser, ApplicationRole, Guid>
    {
    public ApplicationDbContext(
        DbContextOptions<ApplicationDbContext> options)
        : base(options)
        {

        }


    public DbSet<Child> Children { get; set; }

    public DbSet<Activity> Activities { get; set; }

    public DbSet<Category> Categories { get; set; }

    public DbSet<InitialAssessment> InitialAssessments { get; set; }

    public DbSet<InitialAssessmentActivity> InitialAssessmentActivities
        { get; set; }

    public DbSet<TrainingPlan> TrainingPlans { get; set; }

    public DbSet<TrainingPlanActivity> TrainingPlanActivities
        { get; set; }

    public DbSet<ActivityAttempt> ActivityAttempts { get; set; }

    public DbSet<Report> Reports { get; set; }

    public DbSet<TeacherNote> TeacherNotes { get; set; }

    public DbSet<Conversation> Conversations { get; set; }

    public DbSet<Message> Messages { get; set; }

    public DbSet<ActivityQuestion> ActivityQuestions { get; set; }

    public DbSet<QuestionOption> QuestionOptions { get; set; }
    public DbSet<InitialAssessmentConfig> InitialAssessmentConfigs { get; set; }
    protected override void OnModelCreating(ModelBuilder builder)
        {
        base.OnModelCreating(builder);

        builder.ApplyConfigurationsFromAssembly(
            typeof(ApplicationDbContext).Assembly);

        // =====================================================
        // Child
        // =====================================================

        // كل طفل له ولي أمر واحد
        // وولي الأمر يمكن أن يكون له عدة أطفال
        builder.Entity<Child>()
            .HasOne(c => c.Parent)
            .WithMany(u => u.ParentChildren)
            .HasForeignKey(c => c.ParentId)
            .OnDelete(DeleteBehavior.Restrict);

        // كل طفل يمكن أن يكون له أخصائي واحد
        // والأخصائي يمكن أن يشرف على عدة أطفال
        builder.Entity<Child>()
            .HasOne(c => c.Specialist)
            .WithMany(u => u.SpecialistChildren)
            .HasForeignKey(c => c.SpecialistId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.Entity<Child>()
            .Property(c => c.Gender)
            .HasConversion<string>();

        // =====================================================
        // Activities
        // =====================================================

        // كل نشاط (لعبة/اختبار) مرتبط بتصنيف واحد
        // والتصنيف الواحد فيه عدة أنشطة
        builder.Entity<Activity>()
                .HasOne(a => a.Category)
                .WithMany(c => c.Activities)
                .HasForeignKey(a => a.CategoryId)
                .OnDelete(DeleteBehavior.Restrict);

        // الـ Slug هو اللي بيربط الفرونت باللعبة الفعلية، لازم يكون فريد
        builder.Entity<Activity>()
            .HasIndex(a => a.Slug)
            .IsUnique();

        // =====================================================
        // Initial Assessment
        // =====================================================

        // كل طفل له تقييم أولي واحد فقط
        builder.Entity<InitialAssessment>()
            .HasOne(ia => ia.Child)
            .WithOne(c => c.InitialAssessment)
            .HasForeignKey<InitialAssessment>(ia => ia.ChildId)
            .OnDelete(DeleteBehavior.Cascade);

        // كل تقييم أولي يحتوي على عدة نتائج أنشطة
        builder.Entity<InitialAssessmentActivity>()
            .HasOne(iaa => iaa.InitialAssessment)
            .WithMany(ia => ia.Results)
            .HasForeignKey(iaa => iaa.InitialAssessmentId)
            .OnDelete(DeleteBehavior.Cascade);

        // كل نتيجة داخل التقييم مرتبطة بنشاط واحد
        builder.Entity<InitialAssessmentActivity>()
            .HasOne(iaa => iaa.Activity)
            .WithMany(a => a.InitialAssessmentActivities)
            .HasForeignKey(iaa => iaa.ActivityId)
            .OnDelete(DeleteBehavior.Restrict);



        // =====================================================
        // Training Plan
        // =====================================================

        // كل طفل يمكن أن يكون له عدة خطط تدريب
        builder.Entity<TrainingPlan>()
            .HasOne(tp => tp.Child)
            .WithMany(c => c.TrainingPlans)
            .HasForeignKey(tp => tp.ChildId)
            .OnDelete(DeleteBehavior.Cascade);

        // كل خطة ينشئها أخصائي واحد
        builder.Entity<TrainingPlan>()
            .HasOne(tp => tp.Specialist)
            .WithMany(u => u.TrainingPlansAsSpecialist)
            .HasForeignKey(tp => tp.SpecialistId)
            .OnDelete(DeleteBehavior.Restrict);

        // كل خطة يتابعها معلم واحد
        builder.Entity<TrainingPlan>()
            .HasOne(tp => tp.Teacher)
            .WithMany(u => u.TrainingPlansAsTeacher)
            .HasForeignKey(tp => tp.TeacherId)
            .OnDelete(DeleteBehavior.Restrict);

        // كل خطة تحتوي على عدة ألعاب واختبارات
        builder.Entity<TrainingPlanActivity>()
            .HasOne(tpa => tpa.TrainingPlan)
            .WithMany(tp => tp.Activities)
            .HasForeignKey(tpa => tpa.TrainingPlanId)
            .OnDelete(DeleteBehavior.Cascade);

        // كل نشاط داخل الخطة مرتبط بنشاط من مكتبة Activities
        builder.Entity<TrainingPlanActivity>()
            .HasOne(tpa => tpa.Activity)
            .WithMany(a => a.TrainingPlanActivities)
            .HasForeignKey(tpa => tpa.ActivityId)
            .OnDelete(DeleteBehavior.Restrict);





        // =====================================================
        // Reports
        // =====================================================

        // كل طفل يمكن أن يكون له عدة تقارير
        builder.Entity<Report>()
            .HasOne(r => r.Child)
            .WithMany(c => c.Reports)
            .HasForeignKey(r => r.ChildId)
            .OnDelete(DeleteBehavior.Cascade);

        // كل تقرير ينشئه أخصائي واحد
        builder.Entity<Report>()
            .HasOne(r => r.Specialist)
            .WithMany(u => u.ReportsCreated)
            .HasForeignKey(r => r.SpecialistId)
            .OnDelete(DeleteBehavior.Restrict);

        // =====================================================
        // Teacher Notes
        // =====================================================

        // كل ملاحظة تخص طفلًا واحدًا
        builder.Entity<TeacherNote>()
            .HasOne(tn => tn.Child)
            .WithMany(c => c.TeacherNotes)
            .HasForeignKey(tn => tn.ChildId)
            .OnDelete(DeleteBehavior.Cascade);

        // كل ملاحظة يكتبها معلم واحد
        builder.Entity<TeacherNote>()
            .HasOne(tn => tn.Teacher)
            .WithMany(u => u.TeacherNotes)
            .HasForeignKey(tn => tn.TeacherId)
            .OnDelete(DeleteBehavior.Restrict);



        // =====================================================
        // Conversations
        // =====================================================

        builder.Entity<Conversation>()
            .HasOne(c => c.UserA)
            .WithMany(u => u.ConversationsAsSender)
            .HasForeignKey(c => c.UserAId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.Entity<Conversation>()
            .HasOne(c => c.UserB)
            .WithMany(u => u.ConversationsAsReceiver)
            .HasForeignKey(c => c.UserBId)
            .OnDelete(DeleteBehavior.Restrict);

        // =====================================================
        // Messages
        // =====================================================

        builder.Entity<Message>()
            .HasOne(m => m.Conversation)
            .WithMany(c => c.Messages)
            .HasForeignKey(m => m.ConversationId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.Entity<Message>()
            .HasOne(m => m.Sender)
            .WithMany(u => u.MessagesSent)
            .HasForeignKey(m => m.SenderId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.Entity<Message>()
            .HasOne(m => m.Receiver)
            .WithMany(u => u.MessagesReceived)
            .HasForeignKey(m => m.ReceiverId)
            .OnDelete(DeleteBehavior.Restrict);


        builder.Entity<ActivityQuestion>()
    .HasOne(x => x.Activity)
    .WithMany(x => x.Questions)
    .HasForeignKey(x => x.ActivityId)
    .OnDelete(DeleteBehavior.Cascade);


        builder.Entity<QuestionOption>()
            .HasOne(x => x.Question)
            .WithMany(x => x.Options)
            .HasForeignKey(x => x.QuestionId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.Entity<Activity>()
      .HasIndex(x => x.Slug)
      .IsUnique()
      .HasFilter("[IsDeleted] = 0");
        // كل إعداد بالتقييم الأولي مرتبط بنشاط واحد من مكتبة Activities
        builder.Entity<InitialAssessmentConfig>()
            .HasOne(c => c.Activity)
            .WithMany()
            .HasForeignKey(c => c.ActivityId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.Entity<ActivityQuestion>()
    .Property(q => q.Type)
    .HasConversion<string>();
        }
    }