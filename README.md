# 图片转换工具便携版说明

## 什么是便携版

便携版是指不需要安装即可运行的程序版本，您可以将其放在U盘、移动硬盘或任何文件夹中直接运行，无需修改系统注册表或安装依赖项。

## 构建便携版

### 方法1：使用dotnet命令行构建

```bash
dotnet publish HelloNet10.csproj -c Release -r win-x64 --self-contained true /p:PublishSingleFile=true /p:PublishTrimmed=true /p:IncludeNativeLibrariesForSelfExtract=true
```

参数说明：
- `-c Release`: 使用Release配置构建
- `-r win-x64`: 构建Windows 64位版本
- `--self-contained true`: 创建自包含的应用程序
- `/p:PublishSingleFile=true`: 将所有文件打包为单个可执行文件
- `/p:PublishTrimmed=true`: 裁剪未使用的代码以减小文件大小
- `/p:IncludeNativeLibrariesForSelfExtract=true`: 包含本地库并在运行时提取

### 方法2：构建32位版本

```bash
dotnet publish HelloNet10.csproj -c Release -r win-x86 --self-contained true /p:PublishSingleFile=true /p:PublishTrimmed=true /p:IncludeNativeLibrariesForSelfExtract=true
```

## 构建输出

构建完成后，可执行文件将位于以下目录：

```
bin/Release/net10.0-windows/win-x64/publish/HelloNet10.exe
```

或32位版本：

```
bin/Release/net10.0-windows/win-x86/publish/HelloNet10.exe
```

## 使用便携版

1. 将构建好的`HelloNet10.exe`文件复制到任何位置（如U盘、桌面等）
2. 双击运行即可使用图片转换功能
3. 程序将在当前目录创建必要的临时文件（运行结束后会自动清理）

## 功能说明

- **添加文件**：选择要转换的图片文件
- **移除文件**：从列表中移除选中的图片
- **清空列表**：清空所有已添加的图片
- **输出格式**：选择转换后的图片格式（PNG、JPEG、WebP、AVIF）
- **图片质量**：调整输出图片的质量（1-100%）
- **开始转换**：执行图片转换操作

## 依赖项

便携版已包含所有必要的依赖项，包括：
- .NET 10运行时
- ImageMagick库（用于图片处理）
- 所有必要的Windows Forms组件

## 注意事项

1. 首次运行可能需要一些时间解压内部资源
2. 确保目标设备有足够的临时存储空间
3. 便携版不会在系统中留下任何痕迹
4. 转换大量图片时可能会消耗较多内存

## 许可证

本项目采用MIT许可证开源，详情请见LICENSE文件。

---

# MIT许可证

MIT License

Copyright (c) 2025 图片转换工具开发团队

Permission is hereby granted, free of charge, to any person obtaining a copy
of this software and associated documentation files (the "Software"), to deal
in the Software without restriction, including without limitation the rights
to use, copy, modify, merge, publish, distribute, sublicense, and/or sell
copies of the Software, and to permit persons to whom the Software is
furnished to do so, subject to the following conditions:

The above copyright notice and this permission notice shall be included in all
copies or substantial portions of the Software.

THE SOFTWARE IS PROVIDED "AS IS", WITHOUT WARRANTY OF ANY KIND, EXPRESS OR
IMPLIED, INCLUDING BUT NOT LIMITED TO THE WARRANTIES OF MERCHANTABILITY,
FITNESS FOR A PARTICULAR PURPOSE AND NONINFRINGEMENT. IN NO EVENT SHALL THE
AUTHORS OR COPYRIGHT HOLDERS BE LIABLE FOR ANY CLAIM, DAMAGES OR OTHER
LIABILITY, WHETHER IN AN ACTION OF CONTRACT, TORT OR OTHERWISE, ARISING FROM,
OUT OF OR IN CONNECTION WITH THE SOFTWARE OR THE USE OR OTHER DEALINGS IN THE
SOFTWARE.
