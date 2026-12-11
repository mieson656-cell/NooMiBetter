#!/usr/bin/env python3
"""Parse every Unity C# source file with the tree-sitter C# grammar."""
import pathlib
import sys
from tree_sitter import Language, Parser
import tree_sitter_c_sharp

root = pathlib.Path(__file__).resolve().parents[1]
parser = Parser(Language(tree_sitter_c_sharp.language()))
failed = []

for path in sorted((root / "Assets").rglob("*.cs")):
    source = path.read_bytes()
    tree = parser.parse(source)
    stack = [tree.root_node]
    while stack:
        node = stack.pop()
        if node.is_error or node.is_missing:
            row, column = node.start_point
            failed.append(f"{path.relative_to(root)}:{row + 1}:{column + 1}: {node.type}")
        stack.extend(reversed(node.children))

if failed:
    print("\n".join(failed), file=sys.stderr)
    raise SystemExit(1)

count = sum(1 for _ in (root / "Assets").rglob("*.cs"))
print(f"PASS: tree-sitter parsed {count} C# files without syntax errors")
