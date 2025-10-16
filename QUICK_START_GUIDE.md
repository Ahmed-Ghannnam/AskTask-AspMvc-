# 🚀 Event Management System - Quick Start Guide

## 📋 Prerequisites

✅ .NET 6.0 or higher  
✅ PostgreSQL database  
✅ Visual Studio / VS Code / Rider  
✅ Entity Framework Core Tools

---

## ⚡ Quick Setup (3 Steps)

### **Step 1: Update Database**

Apply the migration to create Event tables:

```bash
# Using dotnet CLI
dotnet ef database update

# OR manually run the SQL from the migration file
```

### **Step 2: Run the Application**

```bash
dotnet run
```

### **Step 3: Navigate to Events**

Open your browser and go to:
```
http://localhost:5000/Event/Create
```

Or click the **"Events"** link in the navigation menu.

---

## 🎯 Usage Guide

### **Creating Your First Event**

1. **Navigate to Events** → Click "Create New Event"

2. **Fill Event Details:**
   - Title: `"Annual Tech Conference 2024"` ✅ Required
   - Year: `2024` ✅ Required
   - Start Date: Select a date (optional)
   - End Date: Select a date (optional)
   - Location: `"San Francisco"` (optional)
   - Description: Add event description (optional)
   - Image: Upload event banner (optional)
   - Published: Toggle to publish immediately

3. **Add Sub-Events:**
   - One sub-event is already added for you
   - Fill in:
     - Title: `"Opening Keynote"` ✅ Required
     - Day: `"Day 1"` or `"Monday"` ✅ Required
     - Date: Select specific date (optional)
     - Location: `"Main Hall"` ✅ Required
     - Notes: Additional information (optional)
   
4. **Add More Sub-Events:**
   - Click **"Add Sub-Event"** button
   - Repeat for each session/activity
   - Click **"Remove"** to delete unwanted sub-events

5. **Submit:**
   - Click **"Create Event"**
   - You'll be redirected to the Events list
   - See your new event in a beautiful card layout!

---

## 📸 What You'll See

### **Index Page (Event List)**
```
┌─────────────────────────────────────┐
│  🎨 Event Card                      │
│  ┌──────────────────────────────┐  │
│  │   [Event Image]               │  │
│  │   2024            Published   │  │
│  │   Annual Tech Conference      │  │
│  │   📅 Mar 15 - Mar 17, 2024   │  │
│  │   📍 San Francisco            │  │
│  │   Description...               │  │
│  │   🎯 5 Sub-Events             │  │
│  │   [Details] [Delete]          │  │
│  └──────────────────────────────┘  │
└─────────────────────────────────────┘
```

### **Create Page**
```
┌──────────────────────────────────────┐
│  Event Information                    │
│  ├─ Title       [____________]       │
│  ├─ Year        [____]               │
│  ├─ Dates       [____] [____]        │
│  ├─ Location    [____________]       │
│  ├─ Image       [Choose File]        │
│  ├─ Description [____________]       │
│  └─ Published   [☐]                  │
│                                       │
│  Sub-Events        [Add Sub-Event]   │
│  ┌────────────────────────────────┐  │
│  │ Sub-Event #1      [Remove]     │  │
│  │ ├─ Title      [____________]   │  │
│  │ ├─ Day        [____________]   │  │
│  │ ├─ Date       [____]           │  │
│  │ ├─ Location   [____________]   │  │
│  │ └─ Notes      [____________]   │  │
│  └────────────────────────────────┘  │
│                                       │
│  [Back]  [Create Event]              │
└──────────────────────────────────────┘
```

### **Details Page**
```
┌──────────────────────────────────────┐
│  [Event Image - Full Width]          │
│  Annual Tech Conference      Published│
│  📅 Year: 2024                        │
│  📍 Location: San Francisco           │
│  📆 Mar 15 - Mar 17, 2024            │
│  Description: ...                     │
│                                       │
│  Sub-Events (5)                       │
│  ┌────────────┐  ┌────────────┐     │
│  │ Opening    │  │ Workshops  │     │
│  │ Keynote    │  │            │     │
│  │ Day 1      │  │ Day 1      │     │
│  │ Main Hall  │  │ Room A     │     │
│  └────────────┘  └────────────┘     │
│                                       │
│  [Back to List]                       │
└──────────────────────────────────────┘
```

---

## 🎯 Key Features at a Glance

### **Dynamic Sub-Events**
- ➕ Click "Add Sub-Event" to add more
- ➖ Click "Remove" to delete
- 🔢 Automatic numbering
- 🎬 Smooth animations

### **Smart Defaults**
- One sub-event pre-added
- Current date defaults
- Logical field ordering
- Clear required field indicators (*)

### **Visual Feedback**
- Hover effects on cards
- Status badges (Published/Draft)
- Color-coded icons
- Success/error messages

### **Validation**
- Real-time validation
- Clear error messages
- Required field enforcement
- User-friendly alerts

---

## 🎨 Customization Tips

### **Change Colors**
Edit the CSS in `Create.cshtml` or add to your `site.css`:

```css
/* Primary color (buttons, borders) */
.btn-primary { background-color: #your-color; }
.border-primary { border-color: #your-color; }

/* Status badges */
.badge.bg-success { background-color: #your-color; }
.badge.bg-secondary { background-color: #your-color; }
```

### **Add More Fields**
1. Add property to `Event.cs` or `SubEvent.cs`
2. Add property to corresponding DTO
3. Create migration: `dotnet ef migrations add YourMigrationName`
4. Update the view to include the field
5. Update controller to handle the field

### **Change Layout**
Edit the `Create.cshtml` form layout:
- Change `col-md-6` to `col-md-12` for full-width fields
- Rearrange field order
- Add/remove sections

---

## 🔧 Troubleshooting

### **Migration Issues**
```bash
# List migrations
dotnet ef migrations list

# Remove last migration
dotnet ef migrations remove

# Re-create migration
dotnet ef migrations add AddEventAndSubEventEntities
```

### **Icons Not Showing**
Check that Bootstrap Icons CDN is loaded in `_Layout.cshtml`:
```html
<link rel="stylesheet" href="https://cdn.jsdelivr.net/npm/bootstrap-icons@1.11.0/font/bootstrap-icons.css" />
```

### **JavaScript Not Working**
Check browser console for errors:
1. Ensure jQuery is loaded before `event-create.js`
2. Check file path: `/wwwroot/js/event-create.js`
3. Verify `@section Scripts` is in the view

### **Image Upload Not Working**
1. Check directory exists: `/wwwroot/uploads/events/`
2. Verify file permissions
3. Check `IWebHostEnvironment` injection in controller

---

## 📊 Database Schema Reference

### **Quick Schema Overview**

```sql
Events
├─ Id (UUID, PK)
├─ Title (Required)
├─ Year (Required)
├─ From, To (Optional)
├─ Location, Description (Optional)
├─ ImagePath (Optional)
├─ IsCurrentPublished (Boolean)
└─ CreatedAt, UpdatedAt

SubEvents
├─ Id (UUID, PK)
├─ EventId (UUID, FK → Events)
├─ Title (Required)
├─ Day (Required)
├─ Date (Optional)
├─ Location (Required)
├─ ExtraFields (Optional)
└─ CreatedAt, UpdatedAt
```

### **Relationship**
- One Event → Many SubEvents
- Cascade Delete: Deleting Event deletes all SubEvents

---

## 🎯 Example Scenarios

### **Scenario 1: Tech Conference**
```
Event: "DevCon 2024"
├─ Opening Keynote (Day 1, Main Stage)
├─ Workshop: React Advanced (Day 1, Room A)
├─ Workshop: Node.js Mastery (Day 1, Room B)
├─ Lunch Break (Day 1, Cafeteria)
├─ Panel Discussion (Day 1, Main Stage)
└─ Closing Ceremony (Day 1, Main Stage)
```

### **Scenario 2: Wedding**
```
Event: "Sarah & John's Wedding"
├─ Ceremony (Saturday, Garden)
├─ Cocktail Hour (Saturday, Patio)
├─ Reception (Saturday, Ballroom)
├─ Dinner (Saturday, Ballroom)
└─ Dancing (Saturday, Ballroom)
```

### **Scenario 3: Music Festival**
```
Event: "Summer Music Fest 2024"
├─ Band A (Day 1, Main Stage)
├─ Band B (Day 1, Side Stage)
├─ DJ Set (Day 1, Electronic Tent)
├─ Band C (Day 2, Main Stage)
└─ Headliner (Day 2, Main Stage)
```

---

## 🚀 Next Steps

### **Immediate Actions:**
1. ✅ Create your first event
2. ✅ Test the dynamic sub-event adding/removing
3. ✅ Upload an image
4. ✅ View in Index and Details pages

### **Future Enhancements:**
- 📝 **Edit Functionality** - Modify existing events
- 🔍 **Search & Filter** - Find events quickly
- 📅 **Calendar View** - Visual timeline
- 📧 **Email Notifications** - Event reminders
- 📱 **Mobile App** - React Native/Flutter
- 🌐 **Public Pages** - Share events publicly
- 📊 **Analytics** - Track event popularity
- 🔄 **Recurring Events** - Repeat patterns

---

## 💡 Tips for Best Results

### **For Organizers:**
- Add clear, descriptive titles
- Upload high-quality event images
- Include all relevant sub-events
- Set accurate dates and locations
- Use the description field effectively

### **For Developers:**
- Review the documentation files
- Study the JavaScript for dynamic behavior
- Understand the Entity Framework relationships
- Customize the design to match your brand
- Add authentication/authorization as needed

---

## 📞 Need Help?

### **Documentation:**
- 📖 `EVENT_SYSTEM_DOCUMENTATION.md` - Full technical docs
- 📋 `IMPLEMENTATION_SUMMARY.md` - Implementation overview
- 🚀 `QUICK_START_GUIDE.md` - This file

### **Code Locations:**
- 🎨 **Views:** `/Views/Event/`
- 🧠 **Logic:** `/Controllers/EventController.cs`
- 💾 **Models:** `/Models/Event.cs`, `/Models/SubEvent.cs`
- 📦 **DTOs:** `/DTOs/EventDto.cs`, `/DTOs/SubEventDto.cs`
- ✨ **JavaScript:** `/wwwroot/js/event-create.js`

---

## ✅ Checklist

Before going to production, ensure:

- [ ] Database migration applied
- [ ] Bootstrap Icons loading
- [ ] Upload directory created with permissions
- [ ] JavaScript file loaded correctly
- [ ] Validation working (client & server)
- [ ] Image upload working
- [ ] Navigation link added
- [ ] Tested on multiple devices
- [ ] Error handling working
- [ ] Delete confirmation working

---

**🎉 You're Ready to Start Managing Events!**

Navigate to `/Event/Create` and create your first event with sub-events in a beautiful, intuitive interface.

---

**Happy Event Managing! 🎊**
