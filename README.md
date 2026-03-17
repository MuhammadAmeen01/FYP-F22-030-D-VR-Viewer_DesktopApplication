## 🧩 Implementation Details

### 📌 Planned Modules (FYP-1 Final)

- Select Product from Catalog  
- View Product in 3D Environment  

---

## 🎨 Frontend Implementation

- Developed the user interface using **Unity UI system**.  
- Designed GUI with:
  - Buttons  
  - Navigation bars  
  - Search functionality  
  - Images and visual assets  
- Implemented UI using **Unity assets, frames, and C# scripts**.  
- Built both:
  - Desktop application (from scratch)  
  - Mobile application (from scratch)  
- Converted wireframes and prototypes into fully functional UI screens.  

---

## 🔗 Database Integration

- Implemented product catalog using **Firebase Realtime Database**.  
- Stored 3D object models in Firebase for dynamic access.  
- Integrated Firebase with Unity using **Firebase SDK**.  
- Features:
  - Real-time fetching of 3D models  
  - Dynamic loading of objects into the application  
- Used Unity **GameObjects** to render models.  
- Developed a custom **FirebaseModelLoader script** to download and display models.

---

## 🧱 Importing 3D Models at Runtime

### Challenges Faced:
- 3D models require:
  - Mesh  
  - Materials  
  - Textures (separate files)  
- Difficulty in linking textures and materials correctly at runtime  
- Missing textures when models were loaded dynamically  

### Solution:
- Converted all models into **.glb format**, which bundles:
  - Geometry  
  - Textures  
  - Materials  
- Used **GLTFUtility (open-source package)** since Unity doesn’t support `.glb` by default  
- Enabled seamless runtime loading of complete 3D models from Firebase  

---

## 🖥️ Desktop Application (VR)

- Focused on **Virtual Reality (VR)** experience  
- Integrated **Oculus-specific plugins**  
- Tested using **Oculus Rift headset**  
- Features:
  - Immersive 3D product visualization  
  - VR-based interaction with environment  
- Provided fallback:
  - Users can view models in normal 3D mode without VR  

---

## 📱 Mobile Application (AR)

- Developed using same architecture as desktop version  
- Replaced VR with **Augmented Reality (AR)**  
- Used **Unity XR Interaction Toolkit**  
- Removed Oculus-specific dependencies for mobile builds  

### Features:
- View 3D objects in real-world environment via camera  
- Interact with objects in AR space  
- Real-time placement and visualization  

---

## 🥽 Oculus Rift Setup

- Configured application in **Oculus Developer Mode**  
- Created developer account on Oculus platform  
- Integrated Unity with Oculus using official plugins  
- Application flow:
  - GUI Scene (UI interaction)  
  - VR Scene (3D visualization)  
- Detects VR headset connection automatically  
- Allows both VR and non-VR viewing modes  

---

## 🧪 Testing

### Testing Approach
- Manual testing was performed throughout development  

---

### 🥽 VR Usability Testing Methodology

Manual testing in VR involved evaluating:
- Functionality  
- Immersion  
- User interaction  
- Real-time responsiveness  

---

### ✅ Testing Steps

**1. User Interaction Testing**
- Navigation within the virtual environment  
- Movement across different spaces  

**2. Functional Testing**
- Tested expected workflows  
- Checked edge cases and unexpected behavior  
- Ensured all requirements were covered  

**3. System Behavior Validation**
- Verified system behaves correctly  
- Ensured no unintended actions occur  

**4. Immersion Testing**
- Full 360° environment validation  
- Ensured realistic user experience  
- Verified isolation from real-world interruptions  

---

✨ This implementation ensures a seamless integration of **VR/AR technologies, real-time data handling, and immersive user experience** for interior visualization.
