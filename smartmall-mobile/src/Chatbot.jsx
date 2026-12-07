
import { useEffect, useRef, useState } from "react";
import api from "./api/axios";
import "./Chatbot.css";

export default function Chatbot() {

    // Stores all messages displayed in the conversation.
    const [messages, setMessages] = useState([
        {
            id: 1,
            role: "assistant",
            text: "Hello! Welcome to GCC SmartMall. Ask me anything about mall policies, facilities, and customer information."
        }
    ]);

    // Stores the text entered by the customer.
    const [question, setQuestion] = useState("");

    // Tracks whether the AI is currently processing a question.
    const [isLoading, setIsLoading] = useState(false);

    // Reference to the bottom of the chat area.
    const messagesEndRef = useRef(null);


    // Automatically scroll down whenever a new message appears.
    useEffect(() => {
        messagesEndRef.current?.scrollIntoView({
            behavior: "smooth"
        });
    }, [messages, isLoading]);


    // Handles the customer sending a message.
    async function handleSendMessage(event) {

        
        event.preventDefault();

        
        const trimmedQuestion = question.trim();

        
        if (!trimmedQuestion || isLoading) {
            return;
        }

        
        const userMessage = {
            id: Date.now(),
            role: "user",
            text: trimmedQuestion
        };

        
        setMessages((previousMessages) => [
            ...previousMessages,
            userMessage
        ]);

       
        setQuestion("");

       
        setIsLoading(true);

        try {

            // Check whether the API URL is configured.
            if (!import.meta.env.VITE_API_BASE_URL) {
                throw new Error(
                    "API URL is missing. Please configure VITE_API_BASE_URL."
                );
            }

            // Send the customer question to the existing ASP.NET API.
            const response = await api.post(
                "/Help/ask",
                {
                    question: trimmedQuestion
                },
                {
                    timeout: 60000
                }
            );

            // Get the answer returned by the backend.
            const answer =
                response.data?.answer ??
                response.data?.Answer ??
                "Sorry, I couldn't find an answer.";

            // Create an AI message object.
            const aiMessage = {
                id: Date.now() + 1,
                role: "assistant",
                text: answer
            };

            // Display the AI response in the chat area.
            setMessages((previousMessages) => [
                ...previousMessages,
                aiMessage
            ]);

        } catch (error) {

            
            const errorMessage =
                error.response?.data?.message ||
                error.message ||
                "Something went wrong. Please try again.";

            
            setMessages((previousMessages) => [
                ...previousMessages,
                {
                    id: Date.now() + 2,
                    role: "assistant",
                    text: `Sorry! ${errorMessage}`
                }
            ]);

        } finally {

            
            setIsLoading(false);
        }
    }


    return (
        <main className="chatbot-page">

            {/* Chatbot header */}
            <header className="chatbot-header">

                <div className="chatbot-brand">
                    <div className="chatbot-icon">
                        <span>AI</span>
                    </div>

                    <div>
                        <h1>SmartMall AI Assistant</h1>
                        <p>Your personal mall assistant</p>
                    </div>
                </div>

                <div className="chatbot-status">
                    <span className="status-dot"></span>
                    Online
                </div>

            </header>


            {/* Main conversation area */}
            <section
                className="chatbot-messages"
                aria-label="Chat messages"
                aria-live="polite"
            >

                {messages.map((message) => (

                    <div
                        key={message.id}
                        className={`chat-message ${message.role}`}
                    >

                        {message.role === "assistant" && (
                            <div className="message-avatar">
                                AI
                            </div>
                        )}

                        <div className="message-content">
                            <span className="message-sender">
                                {message.role === "user"
                                    ? "You"
                                    : "SmartMall AI"}
                            </span>

                            <div className="message-bubble">
                                {message.text}
                            </div>
                        </div>

                    </div>

                ))}


                {/* Display while waiting for the AI response */}
                {isLoading && (
                    <div className="chat-message assistant">

                        <div className="message-avatar">
                            AI
                        </div>

                        <div className="message-content">
                            <span className="message-sender">
                                SmartMall AI
                            </span>

                            <div className="message-bubble typing-indicator">
                                Thinking...
                            </div>
                        </div>

                    </div>
                )}

                {/* Used for automatic scrolling */}
                <div ref={messagesEndRef}></div>

            </section>


            {/* Message input area */}
            <form
                className="chatbot-input-area"
                onSubmit={handleSendMessage}
            >

                <input
                    type="text"
                    value={question}
                    onChange={(event) =>
                        setQuestion(event.target.value)
                    }
                    placeholder="Ask anything about SmartMall..."
                    disabled={isLoading}
                    aria-label="Type your question"
                />

                <button
                    type="submit"
                    disabled={!question.trim() || isLoading}
                >
                    {isLoading ? "Sending..." : "Send"}
                </button>

            </form>

            <footer className="chatbot-footer">
                Powered by SmartMall AI Assistant
            </footer>

        </main>
    );
}
