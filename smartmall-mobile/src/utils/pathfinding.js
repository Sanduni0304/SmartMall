export function findShortestPath(nodes, edges, startId, targetId) {
  const nodeMap = new Map(nodes.map((node) => [node.id, node]));

  if (!nodeMap.has(startId) || !nodeMap.has(targetId)) {
    return [];
  }

  const neighbors = new Map(nodes.map((node) => [node.id, []]));

  for (const edge of edges) {
    if (
      !nodeMap.has(edge.startNodeId) ||
      !nodeMap.has(edge.endNodeId)
    ) {
      continue;
    }

    const distance = edge.distance;

    if (!Number.isFinite(distance) || distance < 0) {
      throw new Error(`Invalid distance for edge ${edge.id}`);
    }

    // Corridors can be used in both directions.
    neighbors.get(edge.startNodeId).push({
      id: edge.endNodeId,
      distance,
    });

    neighbors.get(edge.endNodeId).push({
      id: edge.startNodeId,
      distance,
    });
  }

  const distances = new Map(nodes.map((node) => [node.id, Infinity]));
  const previous = new Map();
  const unvisited = new Set(nodeMap.keys());

  distances.set(startId, 0);

  while (unvisited.size > 0) {
    let currentId = null;
    let closestDistance = Infinity;

    for (const id of unvisited) {
      if (distances.get(id) < closestDistance) {
        closestDistance = distances.get(id);
        currentId = id;
      }
    }

    // No more reachable nodes.
    if (currentId === null) break;

    unvisited.delete(currentId);

    if (currentId === targetId) break;

    for (const neighbor of neighbors.get(currentId)) {
      if (!unvisited.has(neighbor.id)) continue;

      const candidate = closestDistance + neighbor.distance;

      if (candidate < distances.get(neighbor.id)) {
        distances.set(neighbor.id, candidate);
        previous.set(neighbor.id, currentId);
      }
    }
  }

  if (distances.get(targetId) === Infinity) {
    return [];
  }

  const path = [];
  let currentId = targetId;

  while (currentId !== undefined) {
    path.push(nodeMap.get(currentId));
    currentId = previous.get(currentId);
  }

  return path.reverse();
}