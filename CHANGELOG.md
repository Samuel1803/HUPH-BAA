# 🧾 CHANGELOG

## [master_update_V101_0_0] - 2025-10-15
> Summary: Major functional and UI improvements across multiple modules including DIO, Alarm Handling, Servo parameters, and Settings management.

---

### 🧱 Core / Global
- **GlobalClass**, **Login**
  - Added `DIChanNum`, `DOChanNum` properties for channel count configuration.

---

### ⚙️ Settings Screen
- Implemented **DIO enable/disable true-false logic**.
- Added **cell selection clear** behavior.
- Updated **sequence mode change** flow.
- Added **stop confirmation** on sequence termination.
- Moved `serial_comm.xml` → `/Data/Settings/` folder for better file organization.

---

### 🧩 ObjectList
- **Advantech Servo**
  - Passed **ECode** as parameter.
  - Added **MotorType** property for type differentiation.

---

### 🔧 DIDO
- Reordered **Axis parameter sequence**.
- Added **ECode** support.
- Updated **DIDO** and **AlarmInfo** files accordingly.

---

### ⚡ MainForm
- Enhanced **button highlight**, **enable**, and **disable** logic.
- Fixed **multiple icon click** issue.
- Prevented **Auto Sequence start** when machine is in **Alarm** state.
- Integrated **Alarm Handler** — resolved **multiple popup issue**.
- Updated **Program.cs** for unified alarm handling.

---

### 🪛 DynamicCylinder
- Updated **cylinder red color** logic for visual clarity.

---

### 🧠 Manual Screen
- Added **IO Stepper Alarm Handling** mechanism.

---

### 🧰 UserControls
- Removed deprecated user controls:
  - `InputState`
  - `OutputState`

---

### 💨 Vacuum
- Added **Vacuum without feedback** operation mode.

---

### 🧪 UI / Testing
- Performed multiple **UI fixes** during testing phase.

---

> ✅ **Overall Improvements**
> - Better error handling and alarm stability.
> - Clearer I/O behavior control.
> - Simplified UI with reduced redundant controls.
> - Improved configuration management and usability.

