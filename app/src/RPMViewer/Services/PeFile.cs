using System.IO;
namespace RPMViewer.Services;
public static class PeFile
{
 public static void Validate(string path)
 {
  using var stream=File.OpenRead(path);using var reader=new BinaryReader(stream);long length=stream.Length;
  void Fail(){throw new InvalidDataException("Componente incompleto ou inválido: "+Path.GetFileName(path)+". Extraia novamente o pacote completo.");}
  if(length<64||reader.ReadUInt16()!=0x5A4D)Fail();stream.Position=60;uint pe=reader.ReadUInt32();if(pe>length-24)Fail();stream.Position=pe;if(reader.ReadUInt32()!=0x4550)Fail();reader.ReadUInt16();ushort sections=reader.ReadUInt16();stream.Position=pe+20;ushort optional=reader.ReadUInt16();long table=pe+24+optional;if(sections==0||sections>1024||table+sections*40>length)Fail();
  for(int i=0;i<sections;i++){stream.Position=table+i*40+16;uint size=reader.ReadUInt32(),offset=reader.ReadUInt32();if((long)offset+size>length)Fail();}
  if(optional>=144)
  {stream.Position=pe+24;bool plus=reader.ReadUInt16()==0x20b;long security=pe+24+(plus?112:96)+32;if(security+8<=table){stream.Position=security;uint offset=reader.ReadUInt32(),size=reader.ReadUInt32();if(size>0&&(long)offset+size>length)Fail();}}
 }
}
