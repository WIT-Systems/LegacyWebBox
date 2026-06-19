# LegacyWebBox

A lightweight, zero-dependency standalone utility designed to access and manage legacy networking infrastructure, hardware appliances, and web interfaces that rely strictly on antiquated internet technologies.

## The Problem
Many End-of-Life (EOL) enterprise assets—such as legacy managed switches, old IP cameras, power distribution units (PDUs), and server management cards—rely heavily on archaic, non-standard JavaScript architectures (like `document.all`) or proprietary Microsoft components. 

Modern browsers (Chrome, Edge, Firefox) have completely deprecated these frameworks or strictly block the insecure/legacy security layers required to view them. This results in missing frame components, broken layouts (such as the infamous "black bar" menu glitch), or complete page-rendering failures.

## The Solution
`LegacyWebBox` leverages the native Microsoft Windows **Trident/MSHTML rendering engine** via a lightweight .NET wrapper window. Because it hooks directly into the underlying corporate compatibility layer baked into Windows 11, it processes legacy web environments flawlessly without the layout errors introduced by modern standards-compliant web engines.

### Key Features
* 🛠️ **Zero Dependencies:** No external runtimes or framework installation required.
* 📦 **Completely Standalone:** Compiles into a single, highly portable executable (~15 KB).
* 🔒 **Interactive Connection Prompt:** Input any IP address or host URL directly at startup.
* 🛑 **No Licensing Hurdles:** Avoid bloated third-party browser extensions or commercial subscriptions.

---

## How to Build Locally

You do not need Visual Studio or complex development suites to build this project. Windows includes the native C# compiler framework out of the box.

### Prerequisites
* A machine running Microsoft Windows (Windows 10 or Windows 11).

### Step-by-Step Compilation

1. Open a command prompt (`cmd.exe`) or terminal in your project directory.
2. Run the following command to invoke the native .NET compiler and compile the binary:

```cmd
C:\Windows\Microsoft.NET\Framework64\v4.0.30319\csc.exe /target:winexe /r:Microsoft.VisualBasic.dll /out:LegacyWebBox.exe Program.cs