Project Title and Description: 
Misión Humedal  is a virtual reality video game in which the user can perform activities related to collecting and sorting waste in a wetland within a time limit.

Technologies Used: 
The following technologies and tools were used to develop the project:
•	Unity 6.3 LTS (6000.3.6f1): Development engine used to build the environment and the virtual reality application.
•	XR Interaction Toolkit: Tool used to implement user interactions with virtual objects.
•	OpenXR: Used to facilitate the operation of the virtual reality experience.
•	Meta Quest SDK: Enabled preparing the project to run on Meta Quest virtual reality headsets.
•	C#: Used to program the actions, functions, and behaviors of the video game.

Procedure to Install the APK: 
The following procedure is based on Meta's official documentation on installing applications via Meta VR Developer Hub (Meta, n.d.):
Set up the Meta Quest headset.
Connect the headset to the computer using a USB-C cable that supports data transfer.
Open Meta VR Developer Hub and verify that the device is recognized.
Select or drag the generated APK file to install it on the headset.
Once the installation is complete, locate and launch the video game from the device's app library.
Note: The instructions above describe the build and installation procedure. Their inclusion in this document does not imply that the process has been executed or verified on a device by the developer.

Known Issues and Future Improvements
The project is in its final version. However, it has the following issues:
1.	If a piece of trash passes through the island floor and the player lets go of it, the trash will fall out of bounds and cannot be recovered until a new game is started.
2.	There is no boundary to prevent the player from walking off the island. Therefore, if the player falls off, they will have to exit the game because there is no restart button.

Artificial Intelligence Tools Used
During the development of the project, artificial intelligence tools were used to support various activities:
ChatGPT: Used as support to generate and review programming scripts.
Gemini: Used to propose the environment's color palette and make inquiries about Unity features.

Reference 
Meta. (s. f.). Instalación de compilaciones en dispositivos mediante Meta Quest Developer Hub. Documentación oficial de Meta
https://developers.meta.com/vr/documentation/native/android/ts-mqdh-deploy-build/ 
Meta. Getting Started with Meta VR Developer Hub.
https://developers.meta.com/vr/documentation/unity/ts-mqdh-getting-started/ 
