
from langchain_openai import ChatOpenAI
from langchain_core.messages import SystemMessage, HumanMessage

from app.config import settings
from app.tools.database_tools import search_shops
from app.tools.knowledge_tools import search_mall_documents
from app.tools.database_tools import (
    search_shops,
    search_food_dining,
    search_facilities,
    search_promotions,
    search_parking_availability,
    search_parking_rates,
    search_parking_slots,
    search_entertainment
)





# Register the available retrieval tools
AVAILABLE_TOOLS = [
    search_shops,
    search_food_dining,
    search_facilities,
    search_promotions,
    search_entertainment,
    search_parking_availability,
    search_parking_rates,
    search_parking_slots,
    search_mall_documents
]

# Create a lookup for executing selected tools
TOOL_MAP = {
    tool.name: tool
    for tool in AVAILABLE_TOOLS
}


# Initialize the LLM
llm = ChatOpenAI(
    model=settings.OPENAI_CHAT_MODEL,
    api_key=settings.OPENAI_API_KEY,
    temperature=0
)

# Allow the LLM to select tools
llm_with_tools = llm.bind_tools(AVAILABLE_TOOLS)


def retrieve_with_orchestrator(question: str) -> dict:
    """
    Let the LLM decide which retrieval tools are needed,
    then execute the selected tools.
    """

    messages = [
        
SystemMessage(
    content="""
You are the retrieval orchestrator for GCC SmartMall.

Your responsibility is to decide which retrieval tools
are required to answer the customer's question.

Available tools:

1. search_shops:
   Use for shop names, products, shop locations,
   floors, units, and opening hours.

2. search_food_dining:
   Use for restaurants, cafes, fast food,
   beverages, grocery stores and dining locations.

3. search_facilities:
   Use for ATMs, washrooms, restrooms, information desks,
   first aid, wheelchair access, elevators and escalators.

4. search_promotions:
   Use for current promotions, discounts, store-specific
   offers, credit card offers, discount percentages,
   promotion conditions and validity.

5. search_mall_documents:
   Use for mall policies, customer guidelines,
   safety rules, parking regulations, and other
   information stored in mall documents.
   
6. search_entertainment:
   Use for cinema, entertainment options,
   entertainment locations, cinema floors and units.
7. search_parking_availability:
   Use for overall parking availability, total capacity,
   and available parking spaces by floor.

8. search_parking_rates:
   Use for hourly parking fees for cars, bikes and vans.

9. search_parking_slots:
   Use for individual parking slot status, slot numbers,
   parking zones, and occupied or available slots.

Rules:
- Select only the tools relevant to the question.
- You may select multiple tools when necessary.
- Do not invent information.
- Do not answer mall information questions yourself.
  Use the available tools to retrieve information.
- For greetings or unrelated questions, tools are
  not required.
"""
)
,
        HumanMessage(content=question)
    ]

    # First LLM call: decide which tools to use
    response = llm_with_tools.invoke(messages)

    retrieved_results = []

    # Execute the tools selected by the LLM
    for tool_call in response.tool_calls:

        tool_name = tool_call["name"]
        tool_args = tool_call["args"]

        selected_tool = TOOL_MAP.get(tool_name)

        if selected_tool is None:
            continue

        print(f"Selected tool: {tool_name}")
        print(f"Tool arguments: {tool_args}")

        result = selected_tool.invoke(tool_args)

        retrieved_results.append({
            "tool": tool_name,
            "content": result
        })

    return {
        "question": question,
        "selected_tools": [
            item["tool"] for item in retrieved_results
        ],
        "retrieved_results": retrieved_results,
        "direct_response": (
            response.content if not response.tool_calls else None
        )
    }
