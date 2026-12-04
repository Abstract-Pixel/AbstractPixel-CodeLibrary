# Structure rules for lint_gm.sh: access words, names, method size and shape, banned calls, empty catch, class width.
# Input: one C# file. Set runtime=1 when the file is in a Runtime folder. Output: LEVEL<tab>line<tab>message.
# Strings, chars and comments are blanked first, so words inside them never count.

function stripAttributes(text,    depth, i, c) {
  while (text ~ /^\[/) {
    depth = 0
    for (i = 1; i <= length(text); i++) {
      c = substr(text, i, 1)
      if (c == "[") depth++
      else if (c == "]") { depth--; if (depth == 0) break }
    }
    text = substr(text, i + 1)
    gsub(/^[ \t]+/, "", text)
  }
  return text
}

function isTypeKind(kind) {
  return kind == "class" || kind == "struct" || kind == "interface" || kind == "enum"
}

# A member header is a method when it has "(" and no "=" before it.
function isMethodHeader(text,    paren, equals) {
  paren = index(text, "(")
  equals = index(text, "=")
  return paren > 0 && (equals == 0 || equals > paren)
}

function countParameters(text,    i, c, depth, angle, commas, inner, start) {
  start = index(text, "(")
  depth = 0; angle = 0; commas = 0; inner = ""
  for (i = start; i <= length(text); i++) {
    c = substr(text, i, 1)
    if (c == "(") { depth++; if (depth == 1) continue }
    else if (c == ")") { depth--; if (depth == 0) break }
    else if (c == "<") angle++
    else if (c == ">") angle--
    else if (c == "," && depth == 1 && angle == 0) commas++
    inner = inner c
  }
  gsub(/[ \t]/, "", inner)
  if (inner == "") return 0
  return commas + 1
}

function checkMethod(text, line,    name, words, count, copy) {
  name = substr(text, 1, index(text, "(") - 1)
  gsub(/[ \t]+$/, "", name)
  sub(/<[^<>]*>$/, "", name)
  match(name, /[A-Za-z_][A-Za-z0-9_]*$/)
  name = substr(name, RSTART, RLENGTH)
  if (name != typeName[depth] && text !~ /(^|[ \t])operator[ \t]/) {
    copy = name
    words = gsub(/[A-Z]/, "", copy)
    if (words > 6 || length(name) > 25)
      print "ERROR\t" line "\tmethod name " name " has " words " words and " length(name) " characters (limit 6 words, 25 characters): shorten it"
  }
  count = countParameters(text)
  if (count > 4) print "ERROR\t" line "\t" name " has " count " parameters (limit 4): group them in a struct or split the method"
}

# Called for each member declaration at the top level of a class, struct or interface.
function checkMember(text, line, isMethod,    kind) {
  kind = stack[depth]
  if (kind == "class" && text ~ /^public[ \t]/) publicCount[depth]++
  if (isMethod) checkMethod(text, line)
  if (kind != "class" && kind != "struct") return
  if (text ~ /^(public|private|internal|protected)[ \t]/) return
  if (text ~ /^(static[ \t]+[A-Za-z_][A-Za-z0-9_]*[ \t]*\(|~|partial[ \t])/) return
  if (isMethod && substr(text, 1, index(text, "(")) ~ /[A-Za-z_]\.[A-Za-z_][A-Za-z0-9_<>, ]*[ \t]*\($/) return
  # An explicit interface property or event (Type IName.Member): C# allows no access word there.
  if (!isMethod && text ~ /[ \t]I[A-Z][A-Za-z0-9_<>, ]*\.[A-Za-z_][A-Za-z0-9_]*[ \t]*(\{|=>|$)/) return
  print "ERROR\t" line "\tfield or method has no access word: write private, public, internal or protected"
}

function checkSerializable(raw, text, line,    afterName, base) {
  if (text !~ /(^|[ \t])public[ \t]/ || text ~ /(^|[ \t])(static|abstract)[ \t]/) return
  afterName = text
  sub(/[ \t]where[ \t].*/, "", afterName)
  if (index(afterName, ":") > 0) {
    base = substr(afterName, index(afterName, ":") + 1)
    gsub(/^[ \t]+/, "", base)
    if (base !~ /^I[A-Z]/) return
  }
  if (raw !~ /Serializable/)
    print "ERROR\t" line "\tpublic class " typeName[depth] " has no base class and no [Serializable]: add [Serializable], or make it internal or static"
}

function openBlock(    raw, text, kind, controls, i) {
  raw = header; gsub(/^[ \t]+|[ \t]+$/, "", raw)
  text = stripAttributes(raw)
  parent = stack[depth]
  sawCode[depth] = 1
  kind = "other"
  if (text ~ /^([A-Za-z]+[ \t]+)*(class|struct|interface|enum|record)[ \t]+[A-Za-z_]/) {
    match(text, /(^|[ \t])(class|struct|interface|enum|record)[ \t]/)
    kind = substr(text, RSTART, RLENGTH)
    gsub(/[ \t]/, "", kind)
    if (kind == "record") kind = "class"
  }
  else if (isTypeKind(parent) && parent != "enum" && parenDepth == 0) {
    if (isMethodHeader(text)) kind = "method"
    else if (index(text, "=") == 0) kind = "property"
    checkMember(text, headerLine, kind == "method")
  }
  else if (text ~ /^(if|else[ \t]+if|for|foreach|while|switch)([ \t(]|$)/) kind = "control"
  else if (text ~ /^catch([ \t(]|$)/) kind = "catch"

  depth++
  stack[depth] = kind
  openLine[depth] = headerLine ? headerLine : NR
  braceLine[depth] = NR
  sawCode[depth] = 0
  publicCount[depth] = 0
  if (isTypeKind(kind)) {
    name = text
    sub(/^.*(^|[ \t])(class|struct|interface|enum|record)[ \t]+/, "", name)
    match(name, /^[A-Za-z_][A-Za-z0-9_]*/)
    typeName[depth] = substr(name, 1, RLENGTH)
    typeTop = depth
    if (kind == "class") checkSerializable(raw, text, openLine[depth])
  }
  if (kind == "method") { methodDepth = depth; nestReported = 0 }
  if (kind == "control" && methodDepth > 0) {
    controls = 0
    for (i = methodDepth + 1; i <= depth; i++) if (stack[i] == "control") controls++
    if (controls > 3 && !nestReported) {
      print "ERROR\t" NR "\tnesting depth " controls " (limit 3): move the inner part into its own method or return early"
      nestReported = 1
    }
  }
}

function closeBlock(    kind, length_, i) {
  kind = stack[depth]
  if (kind == "method") {
    length_ = NR - braceLine[depth] - 1
    if (length_ > 40) print "ERROR\t" openLine[depth] "\tmethod body has " length_ " lines (limit 40): split it into smaller methods"
    methodDepth = 0
  }
  if (kind == "catch" && !sawCode[depth])
    print "ERROR\t" openLine[depth] "\tempty catch block: handle the error or log it with SuperLogger"
  if (kind == "class" && publicCount[depth] > 15)
    print "WARN\t" openLine[depth] "\tclass " typeName[depth] " has " publicCount[depth] " public members (limit 15): make helpers internal or split the class"
  if (depth > 0) depth--
  if (isTypeKind(kind)) {
    typeTop = 0
    for (i = depth; i > 0; i--) if (isTypeKind(stack[i])) { typeTop = i; break }
  }
  sawCode[depth] = 1
}

function endStatement(    raw, text) {
  raw = header; gsub(/^[ \t]+|[ \t]+$/, "", raw)
  text = stripAttributes(raw)
  if (text != "" && text !~ /^=/ && isTypeKind(stack[depth]) && stack[depth] != "enum")
    checkMember(text, headerLine, isMethodHeader(text))
}

{
  code = $0
  gsub(/"([^"\\]|\\.)*"/, "\"\"", code)
  gsub(/'([^'\\]|\\.)'/, "' '", code)
  # Block comments, which may span lines.
  rest = code; code = ""
  while (rest != "") {
    if (inComment) {
      at = index(rest, "*/")
      if (at == 0) { rest = ""; break }
      rest = substr(rest, at + 2); inComment = 0
    } else {
      at = index(rest, "/*")
      if (at == 0) { code = code rest; rest = "" }
      else { code = code substr(rest, 1, at - 1) " "; rest = substr(rest, at + 2); inComment = 1 }
    }
  }
  sub(/\/\/.*/, "", code)
  if (code ~ /^[ \t]*#/) next

  if (match(code, /(^|[^A-Za-z0-9_])const[ \t][^=;]*=/)) {
    name = substr(code, RSTART, RLENGTH - 1)
    gsub(/[ \t]+$/, "", name)
    match(name, /[A-Za-z_][A-Za-z0-9_]*$/)
    name = substr(name, RSTART, RLENGTH)
    if (name !~ /^[A-Z][A-Z0-9_]*$/) print "ERROR\t" NR "\tconst " name " must be UPPER_SNAKE_CASE (for example MAX_SAVE_DELAY)"
  }
  if (runtime) {
    if (findAllowed != 1 && match(code, /(FindObjectOfType|FindObjectsOfType|FindFirstObjectByType|FindAnyObjectByType|FindObjectsByType|GameObject\.Find[ \t]*\()/)) {
      call = substr(code, RSTART, RLENGTH); sub(/[ \t]*\($/, "", call)
      print "ERROR\t" NR "\t" call " is banned in Runtime code: pass the reference in (inspector field, service locator or registry)"
    }
    if (code ~ /Debug\.(Log|LogWarning|LogError)[ \t]*\(/)
      print "ERROR\t" NR "\tDebug.Log in library Runtime code: use SuperLogger from Core"
  }

  for (i = 1; i <= length(code); i++) {
    c = substr(code, i, 1)
    if (c == "(") parenDepth++
    else if (c == ")" && parenDepth > 0) parenDepth--
    if (c == "{") { openBlock(); header = ""; headerLine = 0 }
    else if (c == "}") { closeBlock(); header = ""; headerLine = 0 }
    else if (c == ";" && parenDepth == 0) { endStatement(); header = ""; headerLine = 0 }
    else {
      if (c !~ /[ \t]/) { sawCode[depth] = 1; if (!headerLine) headerLine = NR }
      header = header c
    }
  }
  header = header " "
}
