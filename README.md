# Smart Content Moderator

A high-performance, automated moderation system designed to detect and filter inappropriate user-generated content in real-time. This project demonstrates a scalable microservices architecture that integrates cloud-native AI services with a robust .NET backend.

## 🚀 Overview

The **Smart Content Moderator** provides an end-to-end pipeline for identifying policy-violating content. It was developed to solve the challenge of moderating large volumes of user data without manual intervention, ensuring high accuracy and sub-second latency.

## 🛠 Tech Stack

*   **Language:** C#
*   **Framework:** .NET Core 8
*   **Cloud Services:** AWS (Rekognition for Image Moderation, Amazon Comprehend for NLP)
*   **Architecture:** Microservices / RESTful APIs
*   **Performance:** Asynchronous Task Processing

## ✨ Key Features

*   **Automated Multi-Modal Detection:** Simultaneously scans text and images for spam, hate speech, and explicit content.
*   **Asynchronous Processing:** Utilizes a non-blocking workflow to ensure user experience isn't delayed during heavy moderation tasks.
*   **Custom Safety Thresholds:** Implements a logic layer to tune confidence scores from AI models to meet specific community guidelines.
*   **Scalable Design:** Architected for horizontal scaling to handle significant traffic spikes.

## 🏗 How It Works

1.  **Input:** Content is submitted via a RESTful API endpoint.
2.  **Dispatch:** The system immediately returns a "received" status and queues the moderation task asynchronously.
3.  **Analysis:** The content is sent to AWS Rekognition (Images) and Amazon Comprehend (Text).
4.  **Decision:** A custom rules engine evaluates the scores. If a violation is found, the content is flagged in the database.
5.  **Output:** The system updates the content status, making it visible or blurred on the platform.

## 📈 Technical Challenges Solved

*   **Handling Latency:** Optimized the pipeline by moving heavy AI analysis to background tasks, reducing API response time significantly.
*   **API Efficiency:** Optimized calls to AWS services to ensure cost-efficiency and performance.
