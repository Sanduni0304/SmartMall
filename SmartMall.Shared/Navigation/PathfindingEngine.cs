using System;
using System.Collections.Generic;
using System.Text;

namespace SmartMall.Navigation
{
    public class MapNode
    {
        public int Id { get; set; }
        public double X { get; set; } // The X pixel coordinate on your map
        public double Y { get; set; } // The Y pixel coordinate on your map
        public int FloorId { get; set; } = 0;
    }

    public class MapEdge
    {
        public int Id { get; set; }
        public int StartNodeId { get; set; }
        public int EndNodeId { get; set; }

        // The physical distance between the two nodes (prevents zigzagging)
        public double Weight => Math.Sqrt(Math.Pow(EndX - StartX, 2) + Math.Pow(EndY - StartY, 2));

        // Temporary helpers to calculate weight dynamically
        public double StartX { get; set; }
        public double StartY { get; set; }
        public double EndX { get; set; }
        public double EndY { get; set; }
    }


    public class PathfindingEngine
    {
        public List<MapNode> FindShortestPath(List<MapNode> nodes, List<MapEdge> edges, int startNodeId, int targetNodeId)
        {
            var distances = new Dictionary<int, double>();
            var previousNodes = new Dictionary<int, MapNode>();
            var unvisitedNodes = new List<MapNode>(nodes);

            // Set all distances to infinity initially, except the starting node
            foreach (var node in nodes)
            {
                distances[node.Id] = double.MaxValue;
            }
            distances[startNodeId] = 0;

            while (unvisitedNodes.Count > 0)
            {
                // Grab the closest unvisited node
                unvisitedNodes = unvisitedNodes.OrderBy(n => distances[n.Id]).ToList();
                var currentNode = unvisitedNodes.First();
                unvisitedNodes.Remove(currentNode);

                // If we reached the destination, stop calculating
                if (currentNode.Id == targetNodeId) break;

                // Find all hallways (edges) connected to this intersection (node)
                var neighbors = edges.Where(e => e.StartNodeId == currentNode.Id || e.EndNodeId == currentNode.Id).ToList();

                foreach (var edge in neighbors)
                {
                    // Since hallways go both ways, figure out which end is the neighbor
                    int neighborId = edge.StartNodeId == currentNode.Id ? edge.EndNodeId : edge.StartNodeId;
                    var neighborNode = unvisitedNodes.FirstOrDefault(n => n.Id == neighborId);

                    if (neighborNode == null) continue; // Already visited this neighbor

                    // Calculate total distance to this neighbor from the start
                    double tentativeDistance = distances[currentNode.Id] + edge.Weight;

                    // If this new path is shorter than any previous path found, save it
                    if (tentativeDistance < distances[neighborId])
                    {
                        distances[neighborId] = tentativeDistance;
                        previousNodes[neighborId] = currentNode;
                    }
                }
            }

            // Reconstruct the exact sequence of waypoints from target back to start
            var path = new List<MapNode>();
            int current = targetNodeId;

            while (previousNodes.ContainsKey(current))
            {
                path.Add(nodes.First(n => n.Id == current));
                current = previousNodes[current].Id;
            }

            if (distances[targetNodeId] != double.MaxValue)
            {
                path.Add(nodes.First(n => n.Id == startNodeId));
            }

            // Flip it so it goes from Start -> Target
            path.Reverse();
            return path;
        }
    }

}
