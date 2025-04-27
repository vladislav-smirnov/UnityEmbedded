# Unity Android Embedded View Integration (UnityEmbedded)

This project demonstrates how to integrate Unity as an embedded view within Android applications, allowing for two-way communication between the Unity context and the Android host application.

## Overview

This Unity project showcases a 3D scene with animated elements that can communicate with an Android host application. The project enables sending and receiving messages between Unity and Android, displayed through a simple UI.

## Key Components

### Scripts

1. **AnimationScript.cs**
   - Controls the animation of 3D objects (cube)
   - Handles rotation and color transitions

2. **AndroidBridge.cs**
   - Core communication bridge between Unity and Android
   - Handles message passing in both directions
   - Uses Unity's Android plugin framework with conditional compilation
   - Provides events for other components to subscribe to message notifications

3. **UIMessageHandler.cs**
   - Manages the UI elements for displaying messages from Android
   - Handles user interactions (button clicks) to send commands to Android
   - Acts as the user-facing interface for the communication system

### Scene Elements

The main scene (AndroidEmbeddedScene.unity) contains:
- An animated 3D cube
- Text input field for displaying messages from Android
- "Send To Android" button for triggering communication
- Sky material for visual appeal

## How It Works

1. The Unity application loads as an embedded view within an Android application
2. The AndroidBridge initializes communication channels with the Android host
3. Messages can be sent from Unity to Android through the `SendCommand()` method
4. Android can send messages to Unity, which are received by the `ReceiveMessage()` method
5. The UI displays incoming messages and allows sending outbound messages

## Technical Implementation

The communication is handled through the `CommunicationManager` Java class in the Android host application. The Unity side uses `AndroidJavaClass` to interface with this native code.

When in the Unity Editor, the bridge simulates the communication with debug messages for testing purposes.

## Use Cases

- Interactive 3D elements within traditional Android applications
- Mixed 2D/3D user interfaces 
- Games with native Android integration
