# Smart Content Moderator

A high-throughput, automated moderation system designed to detect and filter inappropriate user-generated content. This project leverages a microservices architecture to process text and images in near real-time, ensuring platform safety and compliance with community guidelines.

## 🚀 Overview

The **Smart Content Moderator** provides an automated pipeline for identifying policy-violating content. By integrating cloud-native AI services with a robust .NET backend, the system reduces the need for manual intervention while maintaining high accuracy and low latency.

## 🛠 Tech Stack

*   **Language:** C#
*   **Framework:** .NET Core 8
*   **Cloud Services:** AWS (Rekognition for Image Moderation, Amazon Comprehend for NLP)
*   **Architecture:** Microservices / RESTful APIs
*   **Communication:** Asynchronous Task Processing

## ✨ Key Features

*   **Multi-Modal Moderation:** Simultaneous scanning of text metadata and image uploads.
*   **Automated Filtering:** Real-time identification of spam, hate speech, and explicit visual content.
*   **Scalable Pipeline:** Horizontal scaling and asynchronous execution to handle traffic spikes without affecting user experience.
*   **Hybrid Logic:** Combines pre-trained AI models with custom rule-based filters for business-specific policies.

## 🏗 Architecture & Design

The system is built as a decoupled microservice. When a user uploads content:
1.  The **API Gateway** receives the request and stores the raw data.
2.  An **Asynchronous Task** is triggered to avoid blocking the main thread.
3.  Content is sent to **AWS Rekognition** (for images) and **Amazon Comprehend** (for text).
4.  Results are processed against a **Custom Rules Engine**.
5.  The content is flagged, blurred, or removed based on the calculated safety score.

## 📈 Impact & Challenges

*   **Latency Optimization:** Solved initial processing bottlenecks by implementing a non-blocking, message-based workflow.
*   **Accuracy:** Improved moderation precision by fine-tuning the confidence thresholds for AI-detected labels.
*   **Efficiency:** Successfully automated [X]% of the moderation workload, allowing human moderators to focus only on borderline cases.

## 📄 License

This project was developed as proprietary software during my tenure at Tata Consultancy Services (TCS). The source code is not publicly available.
