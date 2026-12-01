
from app.rag.answer_generator import generate_answer


question = "I lost my wallet. Where should I go?"

answer = generate_answer(question)

print("\nCustomer Question:")
print(question)

print("\nAI Generated Answer:")
print(answer)
