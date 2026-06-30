# AI Coding Assistant (C#)

This project is a mini custom implementation of an AI-powered autonomous coding agent developed as part of the "Build Your Own Claude Code" challenge in order to learn how tool calling and agent loops work. It demonstrates the ability to architect an agentic loop, handle complex tool-calling workflows, and integrate LLMs into local development environments using C#.


# 🚀 Technical Highlights
This project showcases my ability to work with modern AI development paradigms:

Agentic Orchestration: Built a robust agent loop that manages the state between LLM reasoning and real-world tool execution.

Tool Calling & Function Orchestration: Implemented and mapped specialized tools for the LLM, allowing it to interact with the file system and perform developer-focused actions.

API Design: Integrated OpenAI-compatible RESTful endpoints to facilitate seamless communication between the C# application and the language model.

Robust C# Implementation: Utilized modern .NET patterns to handle asynchronous streaming, JSON parsing, and process management.

# 🛠 Tech Stack
Language: C# (.NET 10)

Concepts: Large Language Models (LLMs), Tool Calling, Agentic Loops, RESTful APIs, System Programming.

# 💡 Engineering Challenges & Solutions
The Problem: Designing a system that reliably triggers local functions based on non-deterministic LLM output.

The Solution: I implemented a strongly-typed schema for tool definitions, ensuring that the model's intent is parsed into actionable, executable code within the local environment. This project demonstrates my focus on building reliable, extensible systems in an AI-first context.

# 📂 Project Structure
src/Program.cs: The core engine of the agent. This contains the primary orchestration logic, the agentic loop, and the tool-dispatching mechanism.
src/Functions: The folder containing the encapsulated tools available for the LLM to use.

your_program.sh: A lightweight wrapper for runtime execution, demonstrating command-line utility best practices.