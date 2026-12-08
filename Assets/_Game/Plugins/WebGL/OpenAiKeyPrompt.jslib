mergeInto(LibraryManager.library, {
  GftPromptForOpenAiKey: function (messagePointer) {
    var answer = window.prompt(UTF8ToString(messagePointer), "");
    if (answer === null) {
      return null;
    }

    var size = lengthBytesUTF8(answer) + 1;
    var buffer = _malloc(size);
    stringToUTF8(answer, buffer, size);
    return buffer;
  }
});
