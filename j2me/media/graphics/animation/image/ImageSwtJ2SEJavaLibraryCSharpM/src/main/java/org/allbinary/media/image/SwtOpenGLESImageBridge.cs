// Generated Code Do Not Modify

extern alias OpenGLESJavaLibraryCSharp;
using System;
using System.Linq;
using Image = javax.microedition.lcdui.Image;
using OpenGLUtil = org.allbinary.graphics.opengles.OpenGLUtil;
using OpenGLESImage = org.allbinary.image.opengles.OpenGLESImage;
using OpenGLESImageExclusionUtil = org.allbinary.image.opengles.OpenGLESImageExclusionUtil;

namespace org.allbinary.media.image;

// Shares image operations between the SWT and OpenGL implementations. 
public class SwtOpenGLESImageBridge
{
    private SwtOpenGLESImageBridge()
    {
    }

    public static Image addImage(OpenGLUtil util, Image image)
    {
        return util.addImage(image);
    }

    public static bool isCustomScaling(OpenGLESImageExclusionUtil util, Image image)
    {
        return util.isCustomScaling(image);
    }

    public static OpenGLESImage getOpenGLESImage(Image image)
    {
        return ((OpenGLESImage) image);
    }

    public static Image getBitmapImage(OpenGLESImage image)
    {
        return image.openGLBitmap.getImage();
    }

    public static Image asImage(OpenGLESImage image)
    {
        return image;
    }

}

